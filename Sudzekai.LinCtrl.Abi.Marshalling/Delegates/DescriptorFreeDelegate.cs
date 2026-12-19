namespace Sudzekai.LinCtrl.Abi.Marshalling.Delegates
{
    public delegate void DescriptorFreeDelegate<T>(Descriptor<T> source)
        where T : unmanaged;
}
