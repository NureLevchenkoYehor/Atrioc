using System.Text.Json.Serialization;

namespace Atrioc.Api.Dtos;

public record ReportDto
{
    [JsonPropertyName("device_info")]
    public required DeviceDto DeviceInfo { get; init; }
    [JsonPropertyName("metrics")]
    public MetricsDto? Metrics { get; init; }
}
