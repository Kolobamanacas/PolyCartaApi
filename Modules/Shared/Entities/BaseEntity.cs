namespace PolyCartaApi.Modules.Shared.Entities;

internal abstract class BaseEntity
{
    public const string UnsavedId = "0";

    public string Id { get; set; } = UnsavedId;

    public DateTime DateCreated { get; set; }

    public DateTime DateUpdated { get; set; }
}
