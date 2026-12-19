using Sudzekai.LinCtrl.Abi.Delegates;
using Sudzekai.LinCtrl.Abi.Marshalling.Delegates;
using System.Collections.Concurrent;
using DotNetMarshal = System.Runtime.InteropServices.Marshal;

namespace Sudzekai.LinCtrl.Abi.Marshalling.Internals.Invocation
{
    internal static unsafe class InvocationRegistry
    {
        // Keep the managed callbacks alive while their native descriptors can be invoked.
        private static readonly ConcurrentDictionary<Guid, Delegate> _delegates = [];

        public static UnaryDelegateDescriptor<T> Alloc<T>(UnaryInvocationDelegate<T> del)
            where T : unmanaged
        {
            UnaryInvocationWrapper wrapper = arg =>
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

            var pointer = DotNetMarshal.GetFunctionPointerForDelegate<UnaryInvocationWrapper>(wrapper);
            UnaryDelegateDescriptor<T> descriptor = new((UnaryInvocationPointer)pointer);

            Register(descriptor.Id, wrapper);

            return descriptor;
        }

        public static BinaryDelegateDescriptor<TArg0, TArg1> Alloc<TArg0, TArg1>(
            BinaryInvocationDelegate<TArg0, TArg1> del)
            where TArg0 : unmanaged
            where TArg1 : unmanaged
        {
            BinaryInvocationWrapper wrapper = (arg0, arg1) =>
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

            var pointer = DotNetMarshal.GetFunctionPointerForDelegate<BinaryInvocationWrapper>(wrapper);
            BinaryDelegateDescriptor<TArg0, TArg1> descriptor = new((BinaryInvocationPointer)pointer);

            Register(descriptor.Id, wrapper);

            return descriptor;
        }

        public static void Free(Guid id)
        {
            if (!_delegates.TryRemove(id, out _))
                throw new InvalidOperationException($"Delegate {id} was not registered");
        }

        private static void Register(Guid id, Delegate wrapper)
        {
            if (!_delegates.TryAdd(id, wrapper))
                throw new InvalidOperationException($"Delegate {id} is already registered");
        }
    }
}
