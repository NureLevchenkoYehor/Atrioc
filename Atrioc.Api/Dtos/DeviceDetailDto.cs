using System.Text.Json.Serialization;

namespace Atrioc.Api.Dtos;

public record DeviceDetailDto
{
    [JsonPropertyName("device_id")]
    public required int Id { get; init; }
    [JsonPropertyName("device_name")]
    public string? Name { get; init; }
    [JsonPropertyName("longitude")]
    public required double Longitude { get; init; }
    [JsonPropertyName("latitude")]
    public required double Latitude { get; init; }
    [JsonPropertyName("last_battery_level")]
    public float? LastBatteryLevel { get; init; }
    [JsonPropertyName("last_decibel_level")]
    public double? LastDecibelLevel { get; init; }
    [JsonPropertyName("last_seen_at")]
    public DateTimeOffset? LastSeenAt { get; init; }
    [JsonPropertyName("bound_user_id")]
    public string? BoundUserId { get; init; } = null!;
}
