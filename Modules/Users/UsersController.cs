using PolyCartaApi.Modules.Shared.Configurations.Routing;
using PolyCartaApi.Modules.Shared.Types;
using PolyCartaApi.Modules.Users.Requests;
using PolyCartaApi.Usecases.Users;

namespace PolyCartaApi.Modules.Users;

[Controller]
internal static class UsersController
{
    private const string ModulePath = "/api/v1/users";

    public static void MapUsers(this IEndpointRouteBuilder app)
    {
        app.MapPost($"{ModulePath}/magic-link/get", GetMagicLinkAsync);
        app.MapPost($"{ModulePath}/magic-link/verify", VerifyMagicLinkAsync);
    }

    private static Task<IResult> GetMagicLinkAsync(
        GetMagicLinkRequest request,
        GetMagicLinkUsecase getMagicLinkUsecase,
        CancellationToken cancellationToken)
    {
        return getMagicLinkUsecase.ExecuteAsync(request.Email, cancellationToken);
    }

    private static async Task<IResult> VerifyMagicLinkAsync(
        VerifyMagicLinkRequest request,
        VerifyMagicLinkUsecase verifyMagicLinkUsecase,
        CancellationToken cancellationToken)
    {
        return !string.IsNullOrWhiteSpace(request.Token)
            ? await verifyMagicLinkUsecase.ExecuteAsync(request.Token, cancellationToken)
            : ApiResponse.Fail(ApiResponseCode.TokenIsInvalid);
    }
}
