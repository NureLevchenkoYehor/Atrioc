using Microsoft.EntityFrameworkCore;

namespace Atrioc.Infrastructure;

public class BackendContext(DbContextOptions<BackendContext> options) : DbContext(options)
{
    public DbSet<Device> Devices => Set<Device>();
    public DbSet<DeviceRecord> DeviceRecords => Set<DeviceRecord>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("postgis");
        modelBuilder.HasPostgresExtension("pgcrypto");

        modelBuilder.Entity<Device>(e => {
            e.HasIndex(d => d.SerialNumber)
            .IsUnique();

            e.Property(d => d.Location)
            .HasColumnType("geography(Point, 4326)");

            e.HasIndex(d => d.Location)
            .HasMethod("GIST");

            e.Property(d => d.Name)
            .HasMaxLength(100);

            e.HasIndex(d => d.ApiKey)
            .IsUnique();

            e.Property(d => d.ApiKey)
            .HasDefaultValueSql("encode(gen_random_bytes(32), 'hex')");

            e.HasOne(d => d.Owner)
            .WithMany(u => u.OwnedDevices)
            .HasForeignKey(d => d.OwnerId);

            e.Property(e => e.CreatedAt).HasDefaultValueSql("NOW()");
            e.Property(e => e.UpdatedAt).HasDefaultValueSql("NOW()");
            e.HasQueryFilter(e => e.DeletedAt == null);
            e.HasIndex(e => e.DeletedAt)
            .HasFilter("deleted_at IS NULL");
        })
        .Entity<Device>()
        .ToTable(tb => {
            tb.HasCheckConstraint("ck_device_last_battery_level", "last_battery_level >= 0 AND last_battery_level <= 100");
        });

        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.Auth0Sub)
            .IsUnique();

            e.Property(d => d.Auth0Sub)
            .HasMaxLength(255);

            e.Property(e => e.CreatedAt).HasDefaultValueSql("NOW()");
            e.Property(e => e.UpdatedAt).HasDefaultValueSql("NOW()");
            e.HasQueryFilter(e => e.DeletedAt == null);
            e.HasIndex(e => e.DeletedAt)
            .HasFilter("deleted_at IS NULL");
        });

        modelBuilder.Entity<DeviceRecord>(e => {
            e.HasOne(r => r.Device)
            .WithMany(d => d.Records)
            .HasForeignKey(r => r.DeviceId);

            e.HasIndex(r => new { r.DeviceId, r.Timestamp })
            .IsDescending(false, true);
        });
    }
}
