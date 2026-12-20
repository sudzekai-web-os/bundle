namespace Sudzekai.LinCtrl.Hosting.Internals.Domain.Types.Enums
{
    public enum PluginLifetime
    {
        Unloading,
        Unloaded,

        Loading,
        Loaded,
        
        Initializing,
        Initialized,
        
        Faulted
    }
}
