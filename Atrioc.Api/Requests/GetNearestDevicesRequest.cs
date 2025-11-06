using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Atrioc.Api.Requests;

public record GetNearestDevicesRequest
{
    [Required]
    [JsonPropertyName("longitude")]
    public required double Longitude { get; init; }
    [Required]
    [JsonPropertyName("latitude")]
    public required double Latitude { get; init; }
    [Required]
    [Range(0, int.MaxValue)]
    [JsonPropertyName("radius")]
    public required double Radius { get; init; }
}
