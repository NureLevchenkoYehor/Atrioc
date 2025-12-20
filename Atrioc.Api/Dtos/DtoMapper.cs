using Atrioc.Infrastructure;

namespace Atrioc.Api.Dtos;

public static class DtoMapper
{
    public static DeviceDto FromDevice(Device device) => new()
    {
        Id = device.Id,
        SerialNumber = device.SerialNumber,
        CreatedAt = device.CreatedAt,
        UpdatedAt = device.UpdatedAt,
        ApiKey = device.ApiKey,
        DeletedAt = device.DeletedAt,
        LastBatteryLevel = device.LastBatteryLevel,
        LastDecibelLevel = device.LastDecibelLevel,
        LastSeenAt = device.LastSeen,
        Location = device.Location,
        Name = device.Name,
        OwnerId = device.OwnerId
    };
}
