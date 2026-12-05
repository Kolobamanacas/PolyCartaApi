using Microsoft.EntityFrameworkCore;
using PolyCartaApi.Modules.Shared.Configurations.Database;
using PolyCartaApi.Modules.Shared.Configurations.Usecases;
using PolyCartaApi.Modules.Shared.Types;
using PolyCartaApi.Modules.Users.Entities;

namespace PolyCartaApi.Usecases.Users;

[Usecase]
internal sealed class GetUserByEmailUsecase(AppDbContext db)
{
    public Task<User?> ExecuteAsync(Email email, CancellationToken cancellationToken)
    {
        return db.Set<User>()
            .SingleOrDefaultAsync(u => u.Email == email, cancellationToken);
    }
}
