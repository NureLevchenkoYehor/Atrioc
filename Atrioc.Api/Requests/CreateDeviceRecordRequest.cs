using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Atrioc.Api.Requests;

public record CreateDeviceRecordRequest
{
    [Required]
    [JsonPropertyName("device_id")]
    public required int DeviceId { get; init; }
    [Required]
    [JsonPropertyName("average_decibel_level")]
    public required double AverageDecibelLevel { get; init; }
    [Required]
    [JsonPropertyName("max_decibel_level")]
    public required double MaxDecibelLevel { get; init; }
    [Required]
    [JsonPropertyName("timestamp")]
    public required DateTimeOffset Timestamp { get; init; }
}
