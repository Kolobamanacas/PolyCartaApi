using System.Reflection;

namespace PolyCartaApi.Modules.Shared.Configurations.Usecases;

internal static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUsecases(this IServiceCollection services)
    {
        var usecaseTypes = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t => t.GetCustomAttribute<UsecaseAttribute>() != null);

        foreach (var type in usecaseTypes)
        {
            if (type.IsAbstract)
            {
                throw new InvalidOperationException(
                    $"Usecase {type.FullName} must be a non-static, non-abstract class.");
            }

            services.AddScoped(type);
        }

        return services;
    }
}
