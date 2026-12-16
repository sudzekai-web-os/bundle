using Sudzekai.LinCtrl.Abi.Descriptors;

namespace Sudzekai.LinCtrl.Abi.Marshalling.Types.Delegates
{
    public delegate Descriptor<T> DescriptorAllocDelegate<T>(T source)
        where T : unmanaged;
}
