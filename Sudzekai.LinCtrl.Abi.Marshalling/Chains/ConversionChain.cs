using Sudzekai.LinCtrl.Abi.Marshalling.Delegates;

namespace Sudzekai.LinCtrl.Abi.Marshalling.Chains
{
    public record ConversionChain<TManaged, TUnmanaged>(
        ManagedConversionDelegate<TManaged, TUnmanaged> ToManaged,
        UnmanagedConversionDelegate<TManaged, TUnmanaged> ToUnmanaged)
        where TUnmanaged : unmanaged;
}
