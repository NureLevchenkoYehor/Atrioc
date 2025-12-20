using System.Text.Json.Serialization;

namespace Atrioc.Api.Dtos;

public record UserDto : AuditDto
{
    public required int Id { get; set; }
    [JsonPropertyName("auth0_sub")]
    public string? Auth0Sub { get; set; }
    [JsonPropertyName("email")]
    public string? Email { get; set; }
    [JsonPropertyName("name")]
    public string? Name { get; set; }
    [JsonPropertyName("picture_url")]
    public string? PictureUrl { get; set; }
}
