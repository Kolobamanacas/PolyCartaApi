using System.Reflection;
using Microsoft.EntityFrameworkCore;
using PolyCartaApi.Modules.Shared.Entities;
using PolyCartaApi.Modules.Shared.Types;

namespace PolyCartaApi.Modules.Shared.Configurations.Database;

internal sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ApplyAuditInfo();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        ApplyAuditInfo();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<Email>()
            .HaveConversion<EmailDbConverter>()
            .HaveMaxLength(Email.MaxLength);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entityTypes = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t => t.GetCustomAttribute<DataBaseTableAttribute>() != null);

        foreach (var type in entityTypes)
        {
            var tableName = type.GetCustomAttribute<DataBaseTableAttribute>()?.TableName;

            if (tableName == null)
            {
                throw new ArgumentNullException(
                    $"Table name is not specified for the type {type.FullName}.");
            }

            if (!typeof(BaseEntity).IsAssignableFrom(type))
            {
                throw new InvalidOperationException(
                    $"{type.FullName} is decorated with {nameof(DataBaseTableAttribute)} but does not derive from {nameof(BaseEntity)}.");
            }

            var entityTypeBuilder = modelBuilder.Entity(type);
            entityTypeBuilder.ToTable(tableName);

            entityTypeBuilder.Property(nameof(BaseEntity.Id))
                .HasConversion<long>()
                .HasSentinel(BaseEntity.UnsavedId)
                .HasValueGenerator<TemporaryIdGenerator>()
                .ValueGeneratedOnAdd();

            entityTypeBuilder.Property(nameof(BaseEntity.DateCreated)).HasDefaultValueSql("now()");
            entityTypeBuilder.Property(nameof(BaseEntity.DateUpdated)).HasDefaultValueSql("now()");
        }
    }

    private void ApplyAuditInfo()
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.DateCreated = now;
                entry.Entity.DateUpdated = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.DateUpdated = now;
            }
        }
    }
}
