using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Atrioc.Api.Requests;

public record CreateDeviceRequest
{
    [Required]
    [JsonPropertyName("serial_number")]
    public required string SerialNumber { get; init; }
}
