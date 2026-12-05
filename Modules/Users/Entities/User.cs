using Microsoft.EntityFrameworkCore;
using PolyCartaApi.Modules.Shared.Configurations.Database;
using PolyCartaApi.Modules.Shared.Entities;
using PolyCartaApi.Modules.Shared.Types;

namespace PolyCartaApi.Modules.Users.Entities;

[DataBaseTable("users")]
[Index(nameof(Email), IsUnique = true)]
internal sealed class User : BaseEntity
{
    public required Email Email { get; set; }
}
