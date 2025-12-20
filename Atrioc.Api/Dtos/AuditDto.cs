using System.Text.Json.Serialization;

namespace Atrioc.Api.Dtos;

public record AuditDto
{
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }
    [JsonPropertyName("deleted_at")]
    public DateTimeOffset? DeletedAt { get; init; }
}
