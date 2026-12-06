using PolyCartaApi.Modules.Shared.Configurations.Usecases;
using PolyCartaApi.Modules.Shared.Mailing;
using PolyCartaApi.Modules.Shared.Types;
using PolyCartaApi.Modules.Users.Settings;
using PolyCartaApi.Modules.Users.Utilities;

namespace PolyCartaApi.Usecases.Users;

[Usecase]
internal sealed class GetMagicLinkUsecase(
    CreateMagicLinkTokenUsecase createMagicLinkTokenUsecase,
    IEmailSender emailSender,
    MagicLinkSettings magicLinkSettings)
{
    public async Task<IResult> ExecuteAsync(Email email, CancellationToken cancellationToken)
    {
        var expiresAt = DateTime.UtcNow.AddMinutes(magicLinkSettings.ExpiryMinutes);
        var token = MagicLinkTokenHasher.GenerateToken();
        await createMagicLinkTokenUsecase.ExecuteAsync(email, MagicLinkTokenHasher.Hash(token), expiresAt, cancellationToken);
        await emailSender.SendMagicLinkEmailAsync(email, token, expiresAt, cancellationToken);
        return ApiResponse.Ok<object?>(null);
    }
}
