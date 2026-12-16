using Sudzekai.LinCtrl.Abi.Marshalling.Types.Delegates;

namespace Sudzekai.LinCtrl.Abi.Marshalling.Objects
{
    public record ConversionChain<TManaged, TUnmanaged>(
        ManagedConversionDelegate<TManaged, TUnmanaged> ToManaged,
        UnmanagedConversionDelegate<TManaged, TUnmanaged> ToUnmanaged)
        where TUnmanaged : unmanaged;
}
