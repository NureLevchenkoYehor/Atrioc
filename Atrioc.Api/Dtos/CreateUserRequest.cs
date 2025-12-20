using System.Text.Json.Serialization;

namespace Atrioc.Api.Dtos;

public record CreateUserRequest
{
    [JsonPropertyName("auth0_sub")]
    public required string Auth0Sub { get; set; }
    [JsonPropertyName("email")]
    public string? Email { get; set; }
    [JsonPropertyName("name")]
    public string? Name { get; set; }
    [JsonPropertyName("picture_url")]
    public string? PictureUrl { get; set; }
}
