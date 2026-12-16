using Sudzekai.LinCtrl.Abi.Marshalling.Objects;
using Sudzekai.LinCtrl.Abi.Marshalling.Types.Delegates;

namespace Sudzekai.LinCtrl.Abi.Marshalling
{
    public static partial class Converter
    {
        private static void ThrowIfNotInitialized()
        {
            if (!IsInitialized)
                throw new InvalidOperationException("Converter was not initialized");
        }

        private static bool IsChainRegistered<TManaged, TUnmanaged>()
            where TUnmanaged : unmanaged
            => Storage<TManaged, TUnmanaged>.Instance != null;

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
    }
}
