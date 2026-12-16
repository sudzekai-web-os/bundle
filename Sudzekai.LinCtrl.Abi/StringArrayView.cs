using System.Runtime.InteropServices;

namespace Sudzekai.LinCtrl.Abi
{
    [StructLayout(LayoutKind.Sequential)]
    public unsafe readonly struct StringArrayView(
        StringView* array,
        int count)
    {
        public readonly StringView* Array = array;
        public readonly int Count = count;
    }
}
