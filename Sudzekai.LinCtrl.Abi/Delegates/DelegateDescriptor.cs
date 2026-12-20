using System.Runtime.InteropServices;

namespace Sudzekai.LinCtrl.Abi.Delegates
{
    [StructLayout(LayoutKind.Sequential)]
    public readonly unsafe struct DelegateDescriptor(InvocationPointer del)
    {
        public readonly Guid Id = Guid.NewGuid();

        private readonly InvocationPointer _delegate = del;

        public bool IsNull => _delegate == null;

        public int Invoke()
        {
            if (IsNull)
                throw new InvalidOperationException("Delegate is null");

            return _delegate();
        }
    }
}
