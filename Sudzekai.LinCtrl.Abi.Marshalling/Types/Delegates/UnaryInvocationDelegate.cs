using Sudzekai.LinCtrl.Abi.Descriptors;

namespace Sudzekai.LinCtrl.Abi.Marshalling.Types.Delegates
{
    public delegate void UnaryInvocationDelegate<T>(Descriptor<T> arg)
        where T : unmanaged;

}
