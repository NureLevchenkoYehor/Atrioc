using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Atrioc.Api.Requests;

public record ReportDeviceStateRequest
{
    [Required]
    [JsonPropertyName("last_average_decibel_level")]
    public required double LastAverageDecibelLevel { get; init; }
    [Required]
    [JsonPropertyName("last_max_decibel_level")]
    public required double LastMaxDecibelLevel { get; init; }
    [Required]
    [JsonPropertyName("last_battery_level")]
    public required float LastBatteryLevel { get; set; }
    [Required]
    [JsonPropertyName("last_recorded_at")]
    public required DateTimeOffset LastRecordedAt { get; init; }

    [Required]
    [JsonPropertyName("records")]
    public required IList<CreateDeviceRecordRequest> DeviceRecords { get; set; }
}
