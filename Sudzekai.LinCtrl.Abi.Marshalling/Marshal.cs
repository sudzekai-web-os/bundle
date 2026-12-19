using Sudzekai.LinCtrl.Abi.Delegates;
using Sudzekai.LinCtrl.Abi.Marshalling.Chains;
using Sudzekai.LinCtrl.Abi.Marshalling.Delegates;
using Sudzekai.LinCtrl.Abi.Marshalling.Internals.Invocation;

namespace Sudzekai.LinCtrl.Abi.Marshalling
{
    public static class Marshal
    {
        private static class Storage<T>
            where T : unmanaged
        {
            public static MarshallingChain<T>? Instance;
        }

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

            if (Storage<T>.Instance is not null)
                throw new InvalidOperationException($"Marshalling chain for type {typeof(T)} already registered");

            Storage<T>.Instance = chain;
        }

        public static Descriptor<T> Alloc<T>(T source)
            where T : unmanaged
            => GetChain<T>().Alloc(source);

        public static void Free<T>(Descriptor<T> source)
            where T : unmanaged
            => GetChain<T>().Free(source);

        public static UnaryDelegateDescriptor<T> AllocDelegate<T>(
            UnaryInvocationDelegate<T> del)
            where T : unmanaged
        {
            ArgumentNullException.ThrowIfNull(del);
            ThrowIfNotInitialized();

            return InvocationRegistry.Alloc(del);
        }

        public static BinaryDelegateDescriptor<TArg0, TArg1> AllocDelegate<TArg0, TArg1>(
            BinaryInvocationDelegate<TArg0, TArg1> del)
            where TArg0 : unmanaged
            where TArg1 : unmanaged
        {
            ArgumentNullException.ThrowIfNull(del);
            ThrowIfNotInitialized();

            return InvocationRegistry.Alloc(del);
        }

        public static void FreeDelegate<T>(UnaryDelegateDescriptor<T> del)
            where T : unmanaged
            => FreeDelegate(del.Id);

        public static void FreeDelegate<TArg0, TArg1>(BinaryDelegateDescriptor<TArg0, TArg1> del)
            where TArg0 : unmanaged
            where TArg1 : unmanaged
            => FreeDelegate(del.Id);

        private static MarshallingChain<T> GetChain<T>()
            where T : unmanaged
        {
            ThrowIfNotInitialized();

            return Storage<T>.Instance
                ?? throw new InvalidOperationException(
                    $"Marshalling chain for type {typeof(T)} was not registered");
        }

        private static void FreeDelegate(Guid id)
        {
            ThrowIfNotInitialized();

            InvocationRegistry.Free(id);
        }

        private static void ThrowIfNotInitialized()
        {
            if (!IsInitialized)
                throw new InvalidOperationException("Marshal was not initialized");
        }
    }
}
