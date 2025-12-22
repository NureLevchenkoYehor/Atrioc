using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Atrioc.Api.Dtos;

public record DeviceDto : AuditDto
{
    [JsonPropertyName("device_id")]
    public required int Id { get; init; }
    [JsonPropertyName("serial_number")]
    public string? SerialNumber { get; set; }
    [JsonPropertyName("api_key")]
    public string? ApiKey { get; set; }
    [JsonPropertyName("location")]
    public LocationDto? Location { get; init; }
    [JsonPropertyName("last_battery_level")]
    public float? LastBatteryLevel { get; init; }
    [Column("last_average_decibel_level")]
    public double? LastAverageDecibelLevel { get; set; }
    [Column("last_max_decibel_level")]
    public double? LastMaxDecibelLevel { get; set; }
    [JsonPropertyName("last_seen_at")]
    public DateTimeOffset? LastSeenAt { get; init; }
    [JsonPropertyName("owner_id")]
    public int? OwnerId { get; init; }
    [JsonPropertyName("device_name")]
    public string? Name { get; init; }
}