using NetTopologySuite.Geometries;
using System.ComponentModel.DataAnnotations.Schema;

namespace Atrioc.Infrastructure;

[Table("devices")]
public class Device : BaseEntity
{
    [Column("api_key")]
    public string ApiKey { get; set; } = null!;
    [Column("serial_number")]
    public required string SerialNumber { get; set; }
    [Column("location")]
    public Point? Location { get; set; }
    [Column("last_battery_level", TypeName = "NUMERIC(5,2)")]
    public float? LastBatteryLevel { get; set; }
    [Column("last_decibel_level")]
    public double? LastDecibelLevel { get; set; }
    [Column("last_time_seen")]
    public DateTimeOffset? LastSeen { get; set; }
    [Column("name")]
    public string? Name { get; set; }

    [Column("user_id")]
    public int? OwnerId { get; set; }
    public User? Owner { get; set; }

    public ICollection<DeviceRecord> Records { get; set; } = [];
}
