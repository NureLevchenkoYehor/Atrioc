using Atrioc.Api.Dtos;
using Atrioc.Api.Requests;
using Atrioc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using Npgsql;
using System.Linq;

const string API_URI = "api/v1";
const string DEVICES_URI = $"{API_URI}/devices";
const string USERS_URI = $"{API_URI}/users";
const string RECORDS_URI = $"{API_URI}/records";

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

var services = builder.Services;

services.AddEndpointsApiExplorer();

services.AddSwaggerGen();

services.AddProblemDetails();

services.Configure<RouteHandlerOptions>(o =>
{
    o.ThrowOnBadRequest = false;
});

services.AddSingleton<SoftDeleteInterceptor>();
services.AddSingleton<AuditInterceptor>();

services.AddDbContext<BackendContext>(
    (sp, options) => options
        .UseNpgsql(
            connectionString, 
            npgsqlOptions => npgsqlOptions
                .UseNetTopologySuite())
        .AddInterceptors(
            sp.GetRequiredService<SoftDeleteInterceptor>(),
            sp.GetRequiredService<AuditInterceptor>())
);

var app = builder.Build();


app.UseHttpsRedirection();

app.UseExceptionHandler();

app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapPost(DEVICES_URI, async (CreateDeviceRequest request, BackendContext db) =>
{
    var device = new Device() { SerialNumber = request.SerialNumber };
    db.Devices.Add(device);
    await db.SaveChangesAsync();
    return Results.Ok(DtoMapper.FromDevice(device));
})
.Produces<DeviceDto>(StatusCodes.Status201Created)
.WithTags("Devices");

app.MapGet(DEVICES_URI, async (double? lon, double? lat, double? radius, BackendContext db) =>
{
    if (lon.HasValue && lat.HasValue != radius.HasValue) 
        return Results.BadRequest("Latitude, longitude and radius must be provided together");

    IQueryable<Device> query = db.Devices;

    if (lat.HasValue && lon.HasValue && radius.HasValue)
    {
        if (radius.Value <= 0) return Results.BadRequest("Radius must be greater than 0");

        var point = new Point(lon.Value, lat.Value) { SRID = 4326 };
        query = query
            .Where(d => d.Location != null && d.Location.Distance(point) <= radius.Value)
            .OrderBy(d => d.Location!.Distance(point));
    }

    var devices = await query.Select(d => DtoMapper.FromDevice(d)).ToListAsync();

    return Results.Ok(devices);
})
.Produces<List<DeviceDto>>(StatusCodes.Status200OK)
.WithTags("Devices");

app.MapGet(DEVICES_URI + "/{id:int}", async (int id, BackendContext db) =>
{
    var device = await db.Devices.Select(d => DtoMapper.FromDevice(d)).FirstOrDefaultAsync(d => d.Id == id);
    if (device == null) return Results.NotFound();
    return Results.Ok(device);
})
.Produces<DeviceDto>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound)
.WithTags("Devices");

app.MapPut(DEVICES_URI + "/{id:int}", async (int id, UpdateDeviceRequest request, BackendContext db) =>
{
    var device = await db.Devices.FirstOrDefaultAsync(d => d.Id == id);
    if (device == null) return Results.NotFound();
    device.SerialNumber = request.SerialNumber;
    device.Name = request.Name;
    device.Location = request.Location;
    device.LastBatteryLevel = request.LastBatteryLevel;
    device.LastDecibelLevel = request.LastDecibelLevel;
    device.LastSeen = request.LastSeenAt;
    device.OwnerId = request.OwnerId;
    await db.SaveChangesAsync();
    return Results.Ok(DtoMapper.FromDevice(device));
})
.Produces<DeviceDto>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound)
.WithTags("Devices");

app.MapDelete(DEVICES_URI + "/{id:int}", async (int id, BackendContext db) =>
{
    await db.Devices.Where(d => d.Id == id).ExecuteDeleteAsync();
    return Results.NoContent();
})
.Produces(StatusCodes.Status204NoContent)
.WithTags("Devices");

app.MapPut(DEVICES_URI + "/{id:int}/location", async (int id, UpdateDeviceLocationRequest request, BackendContext db) =>
{
    var device = await db.Devices.FirstOrDefaultAsync(d => d.Id == id);
    if (device == null) return Results.NotFound();
    device.Location = request.Location;
    await db.SaveChangesAsync();
    return Results.Ok(DtoMapper.FromDevice(device));
})
.WithDescription("Set device's location")
.Produces<DeviceDto>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound)
.WithTags("Devices");

app.MapPut(DEVICES_URI + "/{id:int}/owner", async (int id, BindDeviceRequest request, BackendContext db) =>
{
    var device = await db.Devices.FirstOrDefaultAsync(d => d.Id == id);
    if (device == null) return Results.NotFound();
    if (device.OwnerId != null) return Results.Conflict("Device already claimed");
    if (device.SerialNumber != request.SerialNumber) return Results.BadRequest();
    
    // TODO(saloway): id should be recieved from the auth header
    var user = await db.Users.FirstOrDefaultAsync(u => u.Id == request.UserId);
    if (user == null) return Results.BadRequest();

    device.Owner = user;
    device.OwnerId = user.Id;

    await db.SaveChangesAsync();

    return Results.Ok(DtoMapper.FromDevice(device));
})
.WithDescription("Bind the device")
.Produces<DeviceDto>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status403Forbidden)
.Produces(StatusCodes.Status404NotFound)
.WithTags("Devices");

app.MapDelete(DEVICES_URI + "/{id:int}/owner", async (int id, BackendContext db) =>
{
    var device = await db.Devices.FirstOrDefaultAsync(d => d.Id == id);
    if (device == null) return Results.NotFound();
    device.Owner = null;
    device.OwnerId = null;
    await db.SaveChangesAsync();
    return Results.NoContent();
})
.WithDescription("Unbind the device")
.Produces(StatusCodes.Status204NoContent)
.Produces(StatusCodes.Status404NotFound)
.WithTags("Devices");

app.MapPost(DEVICES_URI + "/{id:int}/state", async (int id, ReportDeviceStateRequest request, HttpRequest httpRequest, BackendContext db) =>
{
    if (!httpRequest.Headers.TryGetValue("X-Api-Key", out var apiKeyFromHeader)) return Results.Unauthorized();

    var device = await db.Devices.FirstOrDefaultAsync(d => d.Id == id);
    if (device == null) return Results.NotFound();

    if (!device.ApiKey.Equals(apiKeyFromHeader)) return Results.Unauthorized();

    device.LastBatteryLevel = request.LastBatteryLevel;
    device.LastDecibelLevel = request.LastDecibelLevel;
    device.LastSeen = request.LastRecordedAt;

    var records = request.DeviceRecords.Select(r => new DeviceRecord()
    {
        DeviceId = device.Id,
        Timestamp = r.Timestamp,
        DecibelLevel = r.DecibelLevel,
    });

    db.DeviceRecords.AddRange(records);

    await db.SaveChangesAsync();

    return Results.Ok(records.Select(r => new DeviceRecordDto()
    {
        Id = r.Id,
        DeviceId = r.Id,
        DecibelLevel = r.DecibelLevel,
        Timestamp = r.Timestamp,
    }));
})
.Produces<List<DeviceRecordDto>>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status401Unauthorized)
.Produces(StatusCodes.Status404NotFound)
.WithTags("Devices");

app.MapGet(DEVICES_URI + "/{id:int}/records", async (int id, int? limit, BackendContext db) =>
{
    var deviceExists = await db.Devices.AnyAsync(d => d.Id == id);
    if (!deviceExists) return Results.NotFound();

    var records = await db.DeviceRecords.Where(r => r.DeviceId == id)
    .Select(r => new DeviceRecordDto
    {
        Id = r.Id,
        DeviceId = r.DeviceId,
        DecibelLevel = r.DecibelLevel,
        Timestamp = r.Timestamp
    })
    .OrderByDescending(dr => dr.Timestamp)
    .Take(limit ?? 50)
    .ToListAsync();

    return Results.Ok(records);
})
.Produces<List<DeviceRecordDto>>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound)
.WithTags("Devices");

app.MapGet(RECORDS_URI, async (int? limit, BackendContext db) =>
{
    return await db.DeviceRecords.Select(dr => new DeviceRecordDto()
    {
        Id = dr.Id,
        DeviceId = dr.DeviceId,
        DecibelLevel = dr.DecibelLevel,
        Timestamp = dr.Timestamp
    })
    .OrderByDescending(dr => dr.Timestamp)
    .Take(limit ?? 50)
    .ToListAsync();
})
.Produces<List<DeviceRecordDto>>(StatusCodes.Status200OK)
.WithTags("Device records");

app.MapPost(USERS_URI, async (CreateUserRequest request, BackendContext db) =>
{
    var user = new User() 
    {
        Auth0Sub = request.Auth0Sub,
        Email = request.Email,
        Name = request.Name,
        PictureUrl = request.PictureUrl,
    };
    db.Users.Add(user);
    await db.SaveChangesAsync();
    return Results.Ok(new UserDto()
    {
        Id = user.Id,
        Email = user.Email,
        Auth0Sub = user.Auth0Sub,
        CreatedAt = user.CreatedAt,
        UpdatedAt = user.UpdatedAt,
        DeletedAt = user.DeletedAt,
    });
})
.Produces<UserDto>(StatusCodes.Status201Created)
.WithTags("Users");

app.MapGet(USERS_URI, async (BackendContext db) =>
{
    var users = await db.Users.Select(u => new UserDto()
    {
        Id = u.Id,
        Email = u.Email,
        Auth0Sub = u.Auth0Sub,
        CreatedAt = u.CreatedAt,
        UpdatedAt = u.UpdatedAt,
        DeletedAt = u.DeletedAt,
    }).ToListAsync();

    return Results.Ok(users);
})
.Produces<List<UserDto>>(StatusCodes.Status200OK)
.WithTags("Users");

app.MapGet(USERS_URI + "/{id:int}", async (int id, BackendContext db) =>
{
    var user = await db.Users.Select(u => new UserDto()
    {
        Id = u.Id,
        Email = u.Email,
        Auth0Sub = u.Auth0Sub,
        CreatedAt = u.CreatedAt,
        UpdatedAt = u.UpdatedAt,
        DeletedAt = u.DeletedAt,
    })
    .FirstOrDefaultAsync(u => u.Id == id);
    if (user == null) return Results.NotFound();
    return Results.Ok(user);
})
.Produces<DeviceDto>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound)
.WithTags("Users");

app.MapDelete(USERS_URI + "/{id:int}", async (int id, BackendContext db) =>
{
    await db.Users.Where(u => u.Id == id).ExecuteDeleteAsync();
    return Results.NoContent();
})
.Produces(StatusCodes.Status204NoContent)
.WithTags("Users");

app.Run();
