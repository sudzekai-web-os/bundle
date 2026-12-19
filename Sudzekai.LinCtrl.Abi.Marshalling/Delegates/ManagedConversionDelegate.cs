namespace Sudzekai.LinCtrl.Abi.Marshalling.Delegates
{
    public delegate TManaged ManagedConversionDelegate<out TManaged, in TUnmanaged>(TUnmanaged source)
        where TUnmanaged : unmanaged;
}
