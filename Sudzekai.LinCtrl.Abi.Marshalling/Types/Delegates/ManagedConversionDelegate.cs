namespace Sudzekai.LinCtrl.Abi.Marshalling.Types.Delegates
{
    public delegate TManaged ManagedConversionDelegate<out TManaged, in TUnmanaged>(TUnmanaged source)
        where TUnmanaged : unmanaged;
}
