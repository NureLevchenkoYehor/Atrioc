using System.Text.Json.Serialization;

namespace Atrioc.Api.Dtos;

public record DeviceRecordDto
{
    [JsonPropertyName("record_id")]
    public required int Id { get; init; }
    [JsonPropertyName("device_id")]
    public required int DeviceId { get; init; }
    [JsonPropertyName("average_decibel_level")]
    public required double AverageDecibelLevel { get; init; }
    [JsonPropertyName("max_decibel_level")]
    public required double MaxDecibelLevel { get; init; }
    [JsonPropertyName("timestamp")]
    public required DateTimeOffset Timestamp { get; init; }
}
