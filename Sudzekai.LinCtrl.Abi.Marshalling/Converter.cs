using Sudzekai.LinCtrl.Abi.Marshalling.Chains;
using Sudzekai.LinCtrl.Abi.Marshalling.Delegates;
using Sudzekai.LinCtrl.Abi.Marshalling.Internals.Conversions;

namespace Sudzekai.LinCtrl.Abi.Marshalling
{
    public static class Converter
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
        private static readonly Lock _initializationLock = new();
        private static volatile bool _isInitialized;

        public static bool IsReadOnly { get; private set; }

        public static bool IsInitialized => _isInitialized;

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
            lock (_initializationLock)
            {
                if (IsInitialized)
                    return;

                StringViewConversion.RegisterAll();
                StringViewDeallocators.RegisterAll();

                _isInitialized = true;
            }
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

            if (Storage<TManaged, TUnmanaged>.Instance is not null)
                throw new InvalidOperationException($"Conversion chain for types {typeof(TManaged)}, {typeof(TUnmanaged)} already registered");

            RegisterConversionChain(chain);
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

            RegisterFreeDelegate(free);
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

        internal static void RegisterConversionChain<TManaged, TUnmanaged>(
            ConversionChain<TManaged, TUnmanaged> chain)
            where TUnmanaged : unmanaged
        {
            _registeredTypes.TryAdd(
                typeof(TUnmanaged),
                static () => Deallocator<TUnmanaged>.Instance is not null);

            Storage<TManaged, TUnmanaged>.Instance = chain;
        }

        internal static void RegisterFreeDelegate<TUnmanaged>(FreeDelegate<TUnmanaged> free)
            where TUnmanaged : unmanaged
            => Deallocator<TUnmanaged>.Instance = free;

        private static ConversionChain<TManaged, TUnmanaged> GetChain<TManaged, TUnmanaged>()
            where TUnmanaged : unmanaged
        {
            ThrowIfNotInitialized();

            return Storage<TManaged, TUnmanaged>.Instance
                ?? throw new InvalidOperationException(
                    $"Conversion chain for types {typeof(TManaged)}, {typeof(TUnmanaged)} was not registered");
        }

        private static FreeDelegate<TUnmanaged> GetFreeDelegate<TUnmanaged>()
            where TUnmanaged : unmanaged
        {
            ThrowIfNotInitialized();

            return Deallocator<TUnmanaged>.Instance
                ?? throw new InvalidOperationException(
                    $"Deallocator for type {typeof(TUnmanaged)} was not registered");
        }

        private static void ThrowIfNotInitialized()
        {
            if (!IsInitialized)
                throw new InvalidOperationException("Converter was not initialized");
        }
    }
}
