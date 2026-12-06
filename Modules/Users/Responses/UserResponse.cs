using PolyCartaApi.Modules.Shared.Types;

namespace PolyCartaApi.Modules.Users.Responses;

internal sealed record UserResponse(string Id, Email Email, DateTime DateCreated);
