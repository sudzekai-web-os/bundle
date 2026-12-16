using System.Runtime.InteropServices;

namespace Sudzekai.LinCtrl.Abi.Descriptors
{
    [StructLayout(LayoutKind.Sequential)]
    public unsafe readonly struct BinaryDelegateDescriptor<TArg0, TArg1>(BinaryInvocationPointer del)
        where TArg0 : unmanaged
        where TArg1 : unmanaged
    {
        public readonly Guid Id = Guid.NewGuid();

        private readonly BinaryInvocationPointer _delegate = del;

        public bool IsNull => _delegate == null;

        public int Invoke(Descriptor<TArg0> arg0, Descriptor<TArg1> arg1)
        {
            if (IsNull)
                throw new InvalidOperationException("Delegate is null");

            return _delegate(arg0.Value, arg1.Value);
        }
    }
}
