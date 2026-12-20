namespace Sudzekai.LinCtrl.Hosting.Internals.Domain.Models
{
    public record PluginManifest(
        string Name, 
        string Version, 
        string Description,
        string[] Dependencies);
}
