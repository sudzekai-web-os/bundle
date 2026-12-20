using Sudzekai.LinCtrl.Core;

using System.Runtime.InteropServices;

namespace Sudzekai.LinCtrl.Hosting.Abi
{
    [StructLayout(LayoutKind.Sequential)]
    public struct VTableDescriptor
    {
        public const uint Version = LinCtrlMetadata.AbiVersion;
    }
}
