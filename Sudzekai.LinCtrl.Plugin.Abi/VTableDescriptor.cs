using System.Runtime.InteropServices;

namespace Sudzekai.LinCtrl.Plugin.Abi
{
    [StructLayout(LayoutKind.Sequential)]
    public struct VTableDescriptor
    {
        public const uint Version = 1;
    }
}
