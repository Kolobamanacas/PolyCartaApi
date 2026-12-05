using Microsoft.EntityFrameworkCore;
using PolyCartaApi.Modules.Shared.Configurations.Database;
using PolyCartaApi.Modules.Shared.Configurations.Usecases;
using PolyCartaApi.Modules.Users.Entities;

namespace PolyCartaApi.Usecases.Users;

[Usecase]
internal sealed class GetMagicLinkTokenByHashUsecase(AppDbContext db)
{
    public Task<MagicLinkToken?> ExecuteAsync(string tokenHash, CancellationToken cancellationToken)
    {
        return db.Set<MagicLinkToken>()
            .SingleOrDefaultAsync(t => t.TokenHash == tokenHash, cancellationToken);
    }
}
