using PolyCartaApi.Modules.Shared.Types;

namespace PolyCartaApi.Modules.Shared.Mailing;

/// <summary>
/// Development stand-in for a real email provider: logs the magic link instead of
/// sending it. Swap this registration in Program.cs for a real IEmailSender
/// implementation when one is wired up - no controller changes needed.
/// </summary>
internal sealed partial class ConsoleEmailSender(ILogger<ConsoleEmailSender> logger) : IEmailSender
{
    public Task SendMagicLinkEmailAsync(
        Email email,
        string token,
        DateTime expiresAtUtc,
        CancellationToken cancellationToken = default)
    {
        LogMagicLinkRequested(logger, email, token, expiresAtUtc);
        return Task.CompletedTask;
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Magic link requested for {Email}. Token: {Token} (expires {ExpiresAtUtc:O})")]
    private static partial void LogMagicLinkRequested(ILogger logger, Email email, string token, DateTime expiresAtUtc);
}
