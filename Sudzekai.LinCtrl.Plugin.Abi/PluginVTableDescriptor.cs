using Sudzekai.LinCtrl.Core;
using System.Runtime.InteropServices;
using Sudzekai.LinCtrl.Abi.Delegates;

namespace Sudzekai.LinCtrl.Plugin.Abi
{
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct PluginVTableDescriptor(
        InitializationDelegate initialize, 
        InitializationDelegate build, 
        HttpHandlersDelegate getHttpHandlers,
        HandlersMetadataDelegate getHttpHandlersMetadata,
        DelegateDescriptor dispose)
    {
        public readonly uint Version = LinCtrlMetadata.AbiVersion;

        public readonly InitializationDelegate Initialize = initialize;
        public readonly BuildDelegate Build = build;
        public readonly HttpHandlersDelegate GetHttpHandlers = getHttpHandlers;
        public readonly HandlersMetadataDelegate GetHandlersMetadata = getHttpHandlersMetadata;
        public readonly DelegateDescriptor Dispose = dispose;
    }
}
