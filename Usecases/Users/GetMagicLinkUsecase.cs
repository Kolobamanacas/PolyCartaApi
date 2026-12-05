using PolyCartaApi.Modules.Shared.Configurations.Usecases;
using PolyCartaApi.Modules.Shared.Mailing;
using PolyCartaApi.Modules.Shared.Types;
using PolyCartaApi.Modules.Users.Utilities;

namespace PolyCartaApi.Usecases.Users;

[Usecase]
internal sealed class GetMagicLinkUsecase(
    CreateMagicLinkTokenUsecase createMagicLinkTokenUsecase,
    IEmailSender emailSender,
    IConfiguration configuration)
{
    public async Task<IResult> ExecuteAsync(Email email, CancellationToken cancellationToken)
    {
        var expiryMinutes = configuration.GetValue("MagicLink:ExpiryMinutes", 15);
        var expiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes);
        var token = MagicLinkTokenHasher.GenerateToken();

        await createMagicLinkTokenUsecase.ExecuteAsync(email, MagicLinkTokenHasher.Hash(token), expiresAt, cancellationToken);
        await emailSender.SendMagicLinkEmailAsync(email, token, expiresAt, cancellationToken);

        // Always the same response whether the email is new or existing - avoids leaking registration state.
        return ApiResponse.Ok<object?>(null);
    }
}
