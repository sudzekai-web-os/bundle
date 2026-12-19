using System.Runtime.InteropServices;

namespace Sudzekai.LinCtrl.Abi.Collections
{
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct KeyValuePairView<TKey, TValue>(TKey key, TValue value)
        where TKey : unmanaged
        where TValue : unmanaged
    {
        public readonly TKey Key = key;
        public readonly TValue Value = value;
    }
}
