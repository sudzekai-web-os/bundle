using Sudzekai.LinCtrl.Core;

using System.Runtime.InteropServices;

namespace Sudzekai.LinCtrl.Hosting.Abi
{
    [StructLayout(LayoutKind.Sequential)]
    public struct HostVTableDescriptor()
    {
        public readonly uint Version = LinCtrlMetadata.AbiVersion;
    }
}
