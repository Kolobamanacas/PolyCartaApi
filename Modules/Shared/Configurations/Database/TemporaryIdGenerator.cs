using System.Globalization;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.ValueGeneration;

namespace PolyCartaApi.Modules.Shared.Configurations.Database;

/// <summary>
/// String version of EF Core's TemporaryLongValueGenerator: unique negative placeholder IDs for new entities, which EF replaces with the database-generated ID after insert.
/// </summary>
internal sealed class TemporaryIdGenerator : ValueGenerator<string>
{
    private long current = long.MinValue + 1000;

    public override bool GeneratesTemporaryValues => true;

    public override string Next(EntityEntry entry)
    {
        return Interlocked.Increment(ref current).ToString(CultureInfo.InvariantCulture);
    }
}
