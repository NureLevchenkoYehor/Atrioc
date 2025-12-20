using System.ComponentModel.DataAnnotations.Schema;

namespace Atrioc.Infrastructure;

[Table("users")]
public class User : BaseEntity
{
    [Column("auth0_sub")]
    public required string Auth0Sub { get; set; }
    [Column("email")]
    public string? Email { get; set; }
    [Column("name")]
    public string? Name { get; set; }
    [Column("picture_url")]
    public string? PictureUrl { get; set; }

    public ICollection<Device> OwnedDevices { get; set; } = [];
}
