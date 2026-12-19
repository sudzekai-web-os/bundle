using Sudzekai.LinCtrl.Abi.Marshalling.Delegates;

namespace Sudzekai.LinCtrl.Abi.Marshalling.Chains
{
    public sealed record MarshallingChain<T>(DescriptorAllocDelegate<T> Alloc, DescriptorFreeDelegate<T> Free)
        where T : unmanaged;
}
