using System.Runtime.InteropServices;

namespace Sudzekai.LinCtrl.Abi.Descriptors
{
    [StructLayout(LayoutKind.Sequential)]
    public readonly unsafe struct Descriptor<T>(T* value)
        where T : unmanaged
    {
        public readonly T* Value = value;

        public readonly bool IsNull => Value == null;

        public readonly ref T Reference
        {
            get
            {
                if (IsNull)
                    throw new InvalidOperationException("Descriptor is null");

                return ref *Value;
            }
        }
    }
}
