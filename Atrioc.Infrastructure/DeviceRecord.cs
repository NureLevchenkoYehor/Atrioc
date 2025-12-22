using System.ComponentModel.DataAnnotations.Schema;

namespace Atrioc.Infrastructure;

[Table("device_records")]
public class DeviceRecord
{
    [Column("id")]
    public int Id { get; set; }
    [Column("average_decibel_level")]
    public required double AverageDecibelLevel { get; set; }
    [Column("max_decibel_level")]
    public required double MaxDecibelLevel { get; set; }
    [Column("timestamp")]
    public required DateTimeOffset Timestamp { get; set; }

    [Column("device_id")]
    public required int DeviceId { get; set; }
    public Device Device { get; set; } = null!;
}
