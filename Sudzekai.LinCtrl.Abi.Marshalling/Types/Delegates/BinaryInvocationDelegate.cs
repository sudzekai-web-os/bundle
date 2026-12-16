using Sudzekai.LinCtrl.Abi.Descriptors;

namespace Sudzekai.LinCtrl.Abi.Marshalling.Types.Delegates
{
    public delegate void BinaryInvocationDelegate<TArg0, TArg1>(Descriptor<TArg0> arg0, Descriptor<TArg1> arg1)
        where TArg0 : unmanaged
        where TArg1 : unmanaged;
}
