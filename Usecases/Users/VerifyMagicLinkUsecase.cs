using PolyCartaApi.Modules.Shared.Configurations.Usecases;
using PolyCartaApi.Modules.Shared.Types;
using PolyCartaApi.Modules.Users.Requests;
using PolyCartaApi.Modules.Users.Responses;
using PolyCartaApi.Modules.Users.Utilities;

namespace PolyCartaApi.Usecases.Users;

[Usecase]
internal sealed class VerifyMagicLinkUsecase(
    ConsumeMagicLinkTokenUsecase consumeMagicLinkTokenUsecase,
    GetMagicLinkTokenByHashUsecase getMagicLinkTokenByHashUsecase,
    GetUserByEmailUsecase getUserByEmailUsecase,
    CreateUserUsecase createUserUsecase)
{
    public async Task<IResult> ExecuteAsync(
        string token,
        CancellationToken cancellationToken)
    {
        var tokenHash = MagicLinkTokenHasher.Hash(token);
        var isConsumed = await consumeMagicLinkTokenUsecase.ExecuteAsync(tokenHash, cancellationToken);

        if (!isConsumed)
        {
            return ApiResponse.Fail(ApiResponseCode.TokenIsInvalid);
        }

        var magicLinkToken = await getMagicLinkTokenByHashUsecase.ExecuteAsync(tokenHash, cancellationToken);

        if (magicLinkToken is null)
        {
            return ApiResponse.Fail(ApiResponseCode.TokenIsInvalid);
        }

        var user = await getUserByEmailUsecase.ExecuteAsync(magicLinkToken.Email, cancellationToken);
        user ??= await createUserUsecase.ExecuteAsync(magicLinkToken.Email, cancellationToken);
        return ApiResponse.Ok(new UserResponse(user.Id, user.Email, user.DateCreated));
    }
}
