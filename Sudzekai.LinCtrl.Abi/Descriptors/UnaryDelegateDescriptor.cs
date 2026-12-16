using System.Runtime.InteropServices;

namespace Sudzekai.LinCtrl.Abi.Descriptors
{
    [StructLayout(LayoutKind.Sequential)]
    public readonly unsafe struct UnaryDelegateDescriptor<T>(
        UnaryInvocationPointer del)
        where T : unmanaged
    {
        public readonly Guid Id = Guid.NewGuid();

        private readonly UnaryInvocationPointer _delegate = del;

        public bool IsNull => _delegate == null;

        public int Invoke(Descriptor<T> arg)
        {
            if (IsNull)
                throw new InvalidOperationException("Delegate is null");

            return _delegate(arg.Value);
        }
    }
}
