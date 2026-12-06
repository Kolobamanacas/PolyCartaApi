using System.ComponentModel.DataAnnotations;
using PolyCartaApi.Modules.Shared.Configurations.Settings;

namespace PolyCartaApi.Modules.Users.Settings;

[SettingsSection("MagicLink")]
internal sealed class MagicLinkSettings
{
    [Range(1, 1440)]
    public int ExpiryMinutes { get; init; } = 15;
}
