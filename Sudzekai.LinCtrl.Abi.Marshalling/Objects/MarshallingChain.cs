using Sudzekai.LinCtrl.Abi.Marshalling.Types.Delegates;

namespace Sudzekai.LinCtrl.Abi.Marshalling.Objects
{
    public sealed record MarshallingChain<T>(DescriptorAllocDelegate<T> Alloc, DescriptorFreeDelegate<T> Free)
        where T : unmanaged;
}
