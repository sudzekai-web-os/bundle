using Sudzekai.LinCtrl.Abi.Marshalling.Internals.Chains.Conversion;
using Sudzekai.LinCtrl.Abi.Marshalling.Objects;
using Sudzekai.LinCtrl.Abi.Marshalling.Types.Delegates;

namespace Sudzekai.LinCtrl.Abi.Marshalling
{
    public static partial class Converter
    {
        private static class Storage<TManaged, TUnmanaged>
            where TUnmanaged : unmanaged
        {
            public static ConversionChain<TManaged, TUnmanaged>? Instance;
        }

        private static class Deallocator<TUnmanaged>
            where TUnmanaged : unmanaged
        {
            public static FreeDelegate<TUnmanaged>? Instance;
        }

        private static readonly Dictionary<Type, Func<bool>> _registeredTypes = [];

        public static bool IsReadOnly { get; private set; }
        
        public static bool IsInitialized { get; private set; }

        public static void MakeReadOnly()
        {
            foreach (var (type, hasFreeer) in _registeredTypes)
            {
                if (!hasFreeer())
                    throw new InvalidOperationException(
                        $"Free delegate for '{type.FullName}' is not registered");
            }

            IsReadOnly = true;
            _registeredTypes.Clear();
            _registeredTypes.TrimExcess();
        }

        public static void Initialize()
        {
            ConversionChainsDictionary.RegisterAll();
            DeallocatorsDictionary.RegisterAll();
            IsInitialized = true;
        }

        public static void AddConversionChain<TManaged, TUnmanaged>(
            ManagedConversionDelegate<TManaged, TUnmanaged> toManaged,
            UnmanagedConversionDelegate<TManaged, TUnmanaged> toUnmanaged)
            where TUnmanaged : unmanaged
        {
            ArgumentNullException.ThrowIfNull(toManaged);
            ArgumentNullException.ThrowIfNull(toUnmanaged);

            ConversionChain<TManaged, TUnmanaged> chain = new(toManaged, toUnmanaged);

            AddConversionChain(chain);
        }

        public static void AddConversionChain<TManaged, TUnmanaged>(ConversionChain<TManaged, TUnmanaged> chain)
            where TUnmanaged : unmanaged
        {
            ThrowIfNotInitialized();

            if (IsReadOnly)
                throw new InvalidOperationException("Conversion chains storage is read only");

            ArgumentNullException.ThrowIfNull(chain);
            ArgumentNullException.ThrowIfNull(chain.ToManaged);
            ArgumentNullException.ThrowIfNull(chain.ToUnmanaged);

            if (IsChainRegistered<TManaged, TUnmanaged>())
                throw new InvalidOperationException($"Conversion chain for types {typeof(TManaged)}, {typeof(TUnmanaged)} already registered");

            _registeredTypes.TryAdd(
                typeof(TUnmanaged),
                static () => Deallocator<TUnmanaged>.Instance is not null);

            Storage<TManaged, TUnmanaged>.Instance = chain;
        }

        public static void AddFreeDelegate<TUnmanaged>(FreeDelegate<TUnmanaged> free)
            where TUnmanaged : unmanaged
        {
            ThrowIfNotInitialized();

            if (IsReadOnly)
                throw new InvalidOperationException(
                    "Deallocators storage is read-only");

            ArgumentNullException.ThrowIfNull(free);

            if (Deallocator<TUnmanaged>.Instance is not null)
                throw new InvalidOperationException(
                    $"Deallocator for type {typeof(TUnmanaged)} already registered");

            Deallocator<TUnmanaged>.Instance = free;
        }

        public static TUnmanaged ToUnmanaged<TManaged, TUnmanaged>(TManaged source)
            where TUnmanaged : unmanaged
            => GetChain<TManaged, TUnmanaged>().ToUnmanaged(source);

        public static TManaged ToManaged<TManaged, TUnmanaged>(TUnmanaged source)
            where TUnmanaged : unmanaged
            => GetChain<TManaged, TUnmanaged>().ToManaged(source);

        public static void Free<TUnmanaged>(TUnmanaged unmanaged)
            where TUnmanaged : unmanaged
            => GetFreeDelegate<TUnmanaged>()(unmanaged);
    }
}
