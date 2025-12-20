using NetTopologySuite.Geometries;
using System.Text.Json.Serialization;

namespace Atrioc.Api.Dtos;

public record LocationDto
{
    [JsonPropertyName("longitude")]
    public required double Longitude { get; init; }
    [JsonPropertyName("latitude")]
    public required double Latitude { get; init; }

    public static implicit operator LocationDto?(Point? point) => point == null ? null : new() { Longitude = point.X, Latitude = point.Y };
    public static implicit operator Point?(LocationDto? location) => location == null ? null : new(location.Longitude, location.Latitude) { SRID = 4326 };
}
