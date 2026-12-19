using System.Runtime.InteropServices;

namespace Sudzekai.LinCtrl.Abi.Primitives
{
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct StringView(
        nint address, 
        int length)
    {
        public readonly nint Address = address;
        public readonly int Length = length;
    }
}
