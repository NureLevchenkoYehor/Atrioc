using Microsoft.EntityFrameworkCore;

namespace Atrioc.Infrastructure;

public class BackendContext(DbContextOptions<BackendContext> options) : DbContext(options)
{
    public DbSet<Device> Devices => Set<Device>();
    public DbSet<DeviceRecord> DeviceRecords => Set<DeviceRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("postgis");
        modelBuilder.HasPostgresExtension("pgcrypto");

        modelBuilder.Entity<Device>(e => {
            e.HasIndex(d => d.SerialNumber)
            .IsUnique();

            e.Property(d => d.Location)
            .HasColumnType("geometry(Point, 4326)");

            e.HasIndex(d => d.Location)
            .HasMethod("GIST");

            e.Property(d => d.Name)
            .HasMaxLength(100);

            e.Property(d => d.UserId)
            .HasMaxLength(255);

            e.HasIndex(d => d.ApiKey)
            .IsUnique();

            e.Property(d => d.ApiKey)
            .HasDefaultValueSql("encode(gen_random_bytes(32), 'hex')");
        })
        .Entity<Device>()
        .ToTable(tb => {
            tb.HasCheckConstraint("ck_device_last_battery_level", "last_battery_level >= 0 AND last_battery_level <= 100");
        });


        modelBuilder.Entity<DeviceRecord>(e => {
            e.HasIndex(r => r.DeviceId);

            e.HasOne(r => r.Device)
            .WithMany(d => d.Records)
            .HasForeignKey(r => r.DeviceId);
        });
    }
}
