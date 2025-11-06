using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Atrioc.Api.Requests;

public record ReportDeviceStateRequest
{
    [Required]
    [JsonPropertyName("decibel_level")]
    public required double DecibelLevel { get; init; }
    [Required]
    [JsonPropertyName("timestamp")]
    public required DateTimeOffset Timestamp { get; init; }
}
