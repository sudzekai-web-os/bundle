namespace Sudzekai.LinCtrl.Hosting.Domain.Models
{
    public record PluginManifest(
        string Name, 
        string Version, 
        string Description,
        string[] Dependencies);
}
