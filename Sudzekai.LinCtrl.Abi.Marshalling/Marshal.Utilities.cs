using Sudzekai.LinCtrl.Abi.Marshalling.Objects;
using DotNetMarshal = System.Runtime.InteropServices.Marshal;

namespace Sudzekai.LinCtrl.Abi.Marshalling
{
    public partial class Marshal
    {
        private static void ThrowIfNotInitialized()
        {
            if (!IsInitialized)
                throw new InvalidOperationException("Marhsal was not initialized");
        }

        private static bool IsChainRegistered<T>()
            where T : unmanaged
            => Storage<T>.Instance != null;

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

            if (!_delegates.TryRemove(id, out _))
                throw new InvalidOperationException(
                    $"Delegate {id} was not registered");
        }

        private static TDescriptor AllocDelegate<TDescriptor>(
            Delegate wrappedDelegate,
            Func<nint, TDescriptor> factory,
            Func<TDescriptor, Guid> idSelector)
            where TDescriptor : unmanaged
        {
            ThrowIfNotInitialized();

            var pointer = DotNetMarshal.GetFunctionPointerForDelegate(wrappedDelegate);

            var descriptor = factory(pointer);
            var id = idSelector(descriptor);

            if (!_delegates.TryAdd(id, wrappedDelegate))
                throw new InvalidOperationException(
                    $"Delegate {id} is already registered");

            return descriptor;
        }
    }
}
