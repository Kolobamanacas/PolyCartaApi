using System.ComponentModel.DataAnnotations;
using PolyCartaApi.Modules.Shared.Configurations.Settings;

namespace PolyCartaApi.Modules.Shared.Settings;

[SettingsSection("ConnectionStrings")]
internal sealed class DatabaseSettings
{
    [Required]
    public string PostgreSQL { get; init; } = string.Empty;
}
