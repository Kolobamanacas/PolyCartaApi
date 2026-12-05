using PolyCartaApi.Modules.Shared.Types;

namespace PolyCartaApi.Modules.Shared.Mailing;

internal interface IEmailSender
{
    Task SendMagicLinkEmailAsync(
        Email email,
        string token,
        DateTime expiresAtUtc,
        CancellationToken cancellationToken = default);
}
