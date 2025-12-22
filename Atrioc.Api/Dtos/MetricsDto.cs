using System.Text.Json.Serialization;

namespace Atrioc.Api.Dtos;

public record MetricsDto
{
    [JsonPropertyName("range_start")]
    public DateTimeOffset RangeStart  { get; init; }
    [JsonPropertyName("range_end")]
    public DateTimeOffset RangeEnd { get; init; }
    [JsonPropertyName("overall_average_decibel")]
    public double OverallAverageDecibel  { get; init; }
    [JsonPropertyName("peak_decibel_observed")]
    public double PeakDecibelObserved { get; init; }
    [JsonPropertyName("total_data_points")]
    public int TotalDataPoints { get; init; }
}
