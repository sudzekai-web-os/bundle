namespace Sudzekai.LinCtrl.Hosting.Internals.Domain.Models
{
    internal record PluginManifest(
        string Name, 
        string Version, 
        string Description,
        string EntryPoint,
        string[] Dependencies);
}
