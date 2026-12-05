using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;

namespace PolyCartaApi.Modules.Users.Utilities;

/// <summary>
/// Generates magic-link tokens and hashes them for storage. The raw token is only ever
/// held in memory and emailed to the user - only its hash is persisted, so a database
/// read can never be replayed as a valid link.
/// </summary>
internal static class MagicLinkTokenHasher
{
    public static string GenerateToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(32);
        return Base64Url.EncodeToString(bytes);
    }

    public static string Hash(string token)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexStringLower(hash);
    }
}
