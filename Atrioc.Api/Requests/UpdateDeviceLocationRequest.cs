using Atrioc.Api.Dtos;
using System.Text.Json.Serialization;

namespace Atrioc.Api.Requests;

public record UpdateDeviceLocationRequest
{
    [JsonPropertyName("new_location")]
    public required LocationDto Location { get; init; }
}
