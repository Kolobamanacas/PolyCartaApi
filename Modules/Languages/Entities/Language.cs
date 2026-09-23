using System.ComponentModel.DataAnnotations;
using PolyCartaApi.Modules.Shared.Configurations.Database;
using PolyCartaApi.Modules.Shared.Entities;

namespace PolyCartaApi.Modules.Languages.Entities;

[DataBaseTable("languages")]
internal sealed class Language : BaseEntity
{
    [MaxLength(200)]
    public required string EnglishName { get; set; }

    [MaxLength(200)]
    public required string NativeName { get; set; }

    [MaxLength(200)]
    public required string ThreeLetterIsoCode { get; set; }

    [MaxLength(200)]
    public required string TwoLetterIsoCode { get; set; }
}
