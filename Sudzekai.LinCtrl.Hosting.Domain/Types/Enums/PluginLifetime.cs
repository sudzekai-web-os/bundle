namespace Sudzekai.LinCtrl.Hosting.Domain.Types.Enums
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
