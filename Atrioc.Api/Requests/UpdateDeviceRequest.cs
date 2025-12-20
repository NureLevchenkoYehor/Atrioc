using Atrioc.Api.Dtos;
using System.Text.Json.Serialization;

namespace Atrioc.Api.Requests;

public record UpdateDeviceRequest
{
    [JsonPropertyName("serial_number")]
    public required string SerialNumber { get; set; }
    [JsonPropertyName("device_name")]
    public string? Name { get; init; }
    [JsonPropertyName("location")]
    public LocationDto? Location { get; init; }
    [JsonPropertyName("last_battery_level")]
    public float? LastBatteryLevel { get; init; }
    [JsonPropertyName("last_decibel_level")]
    public double? LastDecibelLevel { get; init; }
    [JsonPropertyName("last_seen_at")]
    public DateTimeOffset? LastSeenAt { get; init; }
    [JsonPropertyName("owner_id")]
    public int? OwnerId { get; init; }
}
