using Sudzekai.LinCtrl.Abi.Descriptors;

namespace Sudzekai.LinCtrl.Abi.Marshalling.Types.Delegates
{
    public delegate void DescriptorFreeDelegate<T>(Descriptor<T> source)
        where T : unmanaged;
}
