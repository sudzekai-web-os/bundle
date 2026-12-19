namespace Sudzekai.LinCtrl.Abi.Marshalling.Delegates
{
    public delegate void FreeDelegate<TUnmanaged>(TUnmanaged obj)
        where TUnmanaged : unmanaged;
}
