namespace PolyCartaApi.Modules.Shared.Configurations.Settings;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
internal sealed class SettingsSectionAttribute(string sectionName) : Attribute
{
    public string SectionName { get; } = sectionName;
}
