using Sudzekai.LinCtrl.Abi.Descriptors;
using Sudzekai.LinCtrl.Abi.Marshalling.Internals.Extensions;
using Sudzekai.LinCtrl.Abi.Marshalling.Internals.Types.Delegates;
using Sudzekai.LinCtrl.Abi.Marshalling.Objects;
using Sudzekai.LinCtrl.Abi.Marshalling.Types.Delegates;
using System.Collections.Concurrent;

namespace Sudzekai.LinCtrl.Abi.Marshalling
{
    public static partial class Marshal
    {
        private static class Storage<T>
            where T : unmanaged
        {
            public static MarshallingChain<T>? Instance;
        }

        private static readonly ConcurrentDictionary<Guid, Delegate> _delegates = [];

        public static bool IsReadOnly { get; private set; }

        public static bool IsInitialized { get; private set; }

        public static void MakeReadOnly() => IsReadOnly = true;

        public static void Initialize()
        {
            IsInitialized = true;
        }

        public static void AddMarshallingChain<T>(
            DescriptorAllocDelegate<T> allocDelegate,
            DescriptorFreeDelegate<T> freeDelegate)
            where T : unmanaged
        {
            ArgumentNullException.ThrowIfNull(allocDelegate);
            ArgumentNullException.ThrowIfNull(freeDelegate);

            MarshallingChain<T> chain = new(allocDelegate, freeDelegate);

            AddMarshallingChain(chain);
        }

        public static void AddMarshallingChain<T>(MarshallingChain<T> chain)
            where T : unmanaged
        {
            ThrowIfNotInitialized();

            if (IsReadOnly)
                throw new InvalidOperationException("Marshalling chains storage is read only");

            ArgumentNullException.ThrowIfNull(chain);
            ArgumentNullException.ThrowIfNull(chain.Alloc);
            ArgumentNullException.ThrowIfNull(chain.Free);

            if (IsChainRegistered<T>())
                throw new InvalidOperationException($"Marshalling chain for type {typeof(T)} already registered");

            Storage<T>.Instance = chain;
        }

        public static Descriptor<T> Alloc<T>(T source)
            where T : unmanaged
            => GetChain<T>().Alloc(source);

        public static void Free<T>(Descriptor<T> source)
            where T : unmanaged
            => GetChain<T>().Free(source);

        public static unsafe UnaryDelegateDescriptor<T> AllocDelegate<T>(
            UnaryInvocationDelegate<T> del)
            where T : unmanaged
        {
            ArgumentNullException.ThrowIfNull(del);

            return AllocDelegate(
                UnaryInvocationWrapper.Wrap(del),
                static ptr => new UnaryDelegateDescriptor<T>((UnaryInvocationPointer)ptr),
                static descriptor => descriptor.Id);
        }

        public static unsafe BinaryDelegateDescriptor<TArg0, TArg1> AllocDelegate<TArg0, TArg1>(
            BinaryInvocationDelegate<TArg0, TArg1> del)
            where TArg0 : unmanaged
            where TArg1 : unmanaged
        {
            ArgumentNullException.ThrowIfNull(del);

            return AllocDelegate(
                BinaryInvocationWrapper.Wrap(del),
                static ptr => new BinaryDelegateDescriptor<TArg0, TArg1>((BinaryInvocationPointer)ptr),
                static descriptor => descriptor.Id);
        }

        public static void FreeDelegate<T>(UnaryDelegateDescriptor<T> del)
            where T : unmanaged
            => FreeDelegate(del.Id);

        public static void FreeDelegate<TArg0, TArg1>(BinaryDelegateDescriptor<TArg0, TArg1> del)
            where TArg0 : unmanaged
            where TArg1 : unmanaged
            => FreeDelegate(del.Id);
    }
}
