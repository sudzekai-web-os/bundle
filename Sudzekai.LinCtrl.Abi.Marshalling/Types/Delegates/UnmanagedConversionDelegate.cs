namespace Sudzekai.LinCtrl.Abi.Marshalling.Types.Delegates
{
    public delegate TUnmanaged UnmanagedConversionDelegate<in TManaged, out TUnmanaged>(TManaged source)
        where TUnmanaged : unmanaged;
}
