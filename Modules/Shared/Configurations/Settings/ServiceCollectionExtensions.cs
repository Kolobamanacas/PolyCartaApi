using System.Reflection;
using Microsoft.Extensions.Options;

namespace PolyCartaApi.Modules.Shared.Configurations.Settings;

internal static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSettings(this IServiceCollection services)
    {
        var registerSettingsMethod = typeof(ServiceCollectionExtensions)
            .GetMethod(nameof(RegisterSettings), BindingFlags.NonPublic | BindingFlags.Static)
            ?? throw new InvalidOperationException($"Method {nameof(RegisterSettings)} was not found.");

        foreach (var type in Assembly.GetExecutingAssembly().GetTypes())
        {
            var settingsSection = type.GetCustomAttribute<SettingsSectionAttribute>();

            if (settingsSection == null)
            {
                continue;
            }

            if (type.IsAbstract)
            {
                throw new InvalidOperationException(
                    $"Settings {type.FullName} must be a non-static, non-abstract class.");
            }

            registerSettingsMethod.MakeGenericMethod(type).Invoke(null, [services, settingsSection.SectionName]);
        }

        return services;
    }

    private static void RegisterSettings<TSettings>(IServiceCollection services, string sectionName)
        where TSettings : class
    {
        services.AddSingleton<IConfigureOptions<TSettings>>(
            serviceProvider => new ConfigureFromConfigurationOptions<TSettings>(
                serviceProvider.GetRequiredService<IConfiguration>().GetSection(sectionName)));

        services.AddOptions<TSettings>()
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton(serviceProvider => serviceProvider.GetRequiredService<IOptions<TSettings>>().Value);
    }
}
