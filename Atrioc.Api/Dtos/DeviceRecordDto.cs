using System.Text.Json.Serialization;

namespace Atrioc.Api.Dtos;

public record DeviceRecordDto
{
    [JsonPropertyName("record_id")]
    public int Id { get; init; }
    [JsonPropertyName("device_id")]
    public int DeviceId { get; init; }
    [JsonPropertyName("decibel_level")]
    public double DecibelLevel { get; init; }
    [JsonPropertyName("timestamp")]
    public DateTimeOffset Timestamp { get; init; }
}
