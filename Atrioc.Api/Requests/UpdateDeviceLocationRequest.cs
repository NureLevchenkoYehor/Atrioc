using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Atrioc.Api.Requests;

public record UpdateDeviceLocationRequest
{
    [Required]
    [JsonPropertyName("longitude")]
    public required double Longitude { get; init; }
    [Required]
    [JsonPropertyName("latitude")]
    public required double Latitude { get; init; }
}
