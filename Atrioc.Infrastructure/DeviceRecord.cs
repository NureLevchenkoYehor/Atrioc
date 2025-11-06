using System.ComponentModel.DataAnnotations.Schema;

namespace Atrioc.Infrastructure;

[Table("device_records")]
public class DeviceRecord
{
    [Column("id")]
    public int Id { get; set; }
    [Column("decibel_level")]
    public double DecibelLevel { get; set; }
    [Column("timestamp")]
    public DateTimeOffset Timestamp { get; set; }

    [Column("device_id")]
    public int DeviceId { get; set; }
    public required Device Device { get; set; }
}
