namespace Sudzekai.LinCtrl.Abi.Marshalling.Types.Delegates
{
    public delegate void FreeDelegate<TUnmanaged>(TUnmanaged obj)
        where TUnmanaged : unmanaged;
}
