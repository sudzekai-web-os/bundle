using System.Runtime.InteropServices;

namespace Sudzekai.LinCtrl.Abi.Delegates
{
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct AsyncBinaryDelegateDescriptor<TArg0, TArg1>(AsyncBinaryInvocationPointer del)
        where TArg0 : unmanaged
        where TArg1 : unmanaged
    {
        public readonly Guid Id = Guid.NewGuid();

        private readonly AsyncBinaryInvocationPointer _delegate = del;
        private InvocationPointer _callbackDelegate;

        public readonly bool IsNull => _delegate == null;
        public readonly bool IsCallbackNull => _callbackDelegate == null;

        public readonly void InvokeAsync(
            Descriptor<TArg0> arg0,
            Descriptor<TArg1> arg1)
        {
            if (IsNull)
                throw new InvalidOperationException("Delegate is null");

            var self = this;

            _ = Task.Run(() =>
            {
                self._delegate(arg0.Value, arg1.Value);

                if (!self.IsCallbackNull)
                    self._callbackDelegate();
            });
        }

        public void SetCallback(InvocationPointer callbackDelegate)
            => _callbackDelegate = callbackDelegate;
    }
}
