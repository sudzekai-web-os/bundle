using System.Runtime.InteropServices;

namespace Sudzekai.LinCtrl.Abi.Collections
{
    [StructLayout(LayoutKind.Sequential)]
    public unsafe readonly struct ArrayView<TValue>(TValue* array, int count)
        where TValue : unmanaged
    {
        public readonly TValue* Array = array;
        public readonly int Count = count;
    }
}
