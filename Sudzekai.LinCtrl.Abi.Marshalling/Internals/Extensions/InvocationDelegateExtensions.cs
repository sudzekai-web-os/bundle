using Sudzekai.LinCtrl.Abi.Descriptors;
using Sudzekai.LinCtrl.Abi.Marshalling.Internals.Types.Delegates;
using Sudzekai.LinCtrl.Abi.Marshalling.Types.Delegates;

namespace Sudzekai.LinCtrl.Abi.Marshalling.Internals.Extensions
{
    internal static class InvocationDelegateExtensions
    {
        extension(UnaryInvocationWrapper)
        {
            public static unsafe UnaryInvocationWrapper Wrap<T>(UnaryInvocationDelegate<T> del)
                where T : unmanaged
            {
                return (arg) =>
                {
                    try
                    {
                        del(new Descriptor<T>((T*)arg));
                        return 0;
                    }
                    catch
                    {
                        return 1;
                    }
                };
            }
        }

        extension(BinaryInvocationWrapper)
        {
            public static unsafe BinaryInvocationWrapper Wrap<TArg0, TArg1>(BinaryInvocationDelegate<TArg0, TArg1> del)
                where TArg0 : unmanaged
                where TArg1 : unmanaged
            {
                return (arg0, arg1) =>
                {
                    try
                    {
                        del(new Descriptor<TArg0>((TArg0*)arg0), new Descriptor<TArg1>((TArg1*)arg1));
                        return 0;
                    }
                    catch
                    {
                        return 1;
                    }
                };
            }
        }
    }
}
