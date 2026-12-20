using Sudzekai.LinCtrl.Plugin.Abi;

namespace Sudzekai.LinCtrl.Hosting.Internals.Domain.Models
{
    internal class PluginVTable
    {
        public uint Version { get; }

        public PluginVTableDescriptor Descriptor { get; }
    }
}
