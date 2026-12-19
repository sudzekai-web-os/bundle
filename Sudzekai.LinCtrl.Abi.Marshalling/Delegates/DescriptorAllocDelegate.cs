namespace Sudzekai.LinCtrl.Abi.Marshalling.Delegates
{
    public delegate Descriptor<T> DescriptorAllocDelegate<T>(T source)
        where T : unmanaged;
}
