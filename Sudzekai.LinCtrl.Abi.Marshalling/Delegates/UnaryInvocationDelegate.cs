namespace Sudzekai.LinCtrl.Abi.Marshalling.Delegates
{
    public delegate void UnaryInvocationDelegate<T>(Descriptor<T> arg)
        where T : unmanaged;

}
