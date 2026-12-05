using PolyCartaApi.Modules.Shared.Types;

namespace PolyCartaApi.Modules.Users.Responses;

internal sealed record UserResponse(long Id, Email Email, DateTime DateCreated);
