using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Atrioc.Api.Requests;

public record BindDeviceRequest
{
    [Required]
    [JsonPropertyName("device_serial_number")]
    public required string SerialNumber { get; set; }
    [Required]
    [JsonPropertyName("user_id")]
    public required int UserId { get; set; }
    [Range(3, 100)]
    [JsonPropertyName("device_name")]
    public string? Name { get; set; }
}
