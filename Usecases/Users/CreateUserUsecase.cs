using PolyCartaApi.Modules.Shared.Configurations.Database;
using PolyCartaApi.Modules.Shared.Configurations.Usecases;
using PolyCartaApi.Modules.Shared.Types;
using PolyCartaApi.Modules.Users.Entities;

namespace PolyCartaApi.Usecases.Users;

[Usecase]
internal sealed class CreateUserUsecase(AppDbContext db)
{
    public async Task<User> ExecuteAsync(Email email, CancellationToken cancellationToken)
    {
        var user = new User { Email = email };

        db.Set<User>().Add(user);
        await db.SaveChangesAsync(cancellationToken);

        return user;
    }
}
