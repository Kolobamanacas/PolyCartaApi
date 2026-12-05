using PolyCartaApi.Modules.Shared.Configurations.Database;
using PolyCartaApi.Modules.Shared.Configurations.Usecases;
using PolyCartaApi.Modules.Shared.Types;
using PolyCartaApi.Modules.Users.Entities;

namespace PolyCartaApi.Usecases.Users;

[Usecase]
internal sealed class CreateMagicLinkTokenUsecase(AppDbContext db)
{
    public async Task<MagicLinkToken> ExecuteAsync(
        Email email,
        string tokenHash,
        DateTime expiresAt,
        CancellationToken cancellationToken)
    {
        var magicLinkToken = new MagicLinkToken
        {
            Email = email,
            TokenHash = tokenHash,
            ExpiresAt = expiresAt,
        };

        db.Set<MagicLinkToken>().Add(magicLinkToken);
        await db.SaveChangesAsync(cancellationToken);

        return magicLinkToken;
    }
}
