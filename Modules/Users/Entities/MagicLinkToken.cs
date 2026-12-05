using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using PolyCartaApi.Modules.Shared.Configurations.Database;
using PolyCartaApi.Modules.Shared.Entities;
using PolyCartaApi.Modules.Shared.Types;

namespace PolyCartaApi.Modules.Users.Entities;

[DataBaseTable("magic_link_tokens")]
[Index(nameof(TokenHash), IsUnique = true)]
[Index(nameof(Email))]
internal sealed class MagicLinkToken : BaseEntity
{
    public required Email Email { get; set; }

    [MaxLength(64)]
    public required string TokenHash { get; set; }

    public required DateTime ExpiresAt { get; set; }

    public DateTime? ConsumedAt { get; set; }
}
