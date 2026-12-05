using Microsoft.EntityFrameworkCore;
using PolyCartaApi.Modules.Shared.Configurations.Database;
using PolyCartaApi.Modules.Shared.Configurations.Usecases;
using PolyCartaApi.Modules.Users.Entities;

namespace PolyCartaApi.Usecases.Users;

[Usecase]
internal sealed class ConsumeMagicLinkTokenUsecase(AppDbContext db)
{
    public async Task<bool> ExecuteAsync(string tokenHash, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;

        // Atomic claim: prevents two concurrent requests from both redeeming the same token.
        var consumedCount = await db.Set<MagicLinkToken>()
            .Where(t => t.TokenHash == tokenHash && t.ConsumedAt == null && t.ExpiresAt > now)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.ConsumedAt, now), cancellationToken);

        return consumedCount > 0;
    }
}
