using System.ComponentModel.DataAnnotations;
using PolyCartaApi.Modules.Shared.Configurations.Database;
using PolyCartaApi.Modules.Shared.Entities;

namespace PolyCartaApi.Modules.Words.Entities;

[DataBaseTable("words")]
internal sealed class Word : BaseEntity
{
    [MaxLength(200)]
    public required string Value { get; set; }

    // [Column("type"), MaxLength(20)]
    // public required string Type { get; set; }
}
