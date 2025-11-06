using System.Text.Json.Serialization;

namespace Atrioc.Api.Dtos;

public record ReportDeviceStateResponseDto
{
    [JsonPropertyName("record_id")]
    public required int RecordId { get; init; }
}
