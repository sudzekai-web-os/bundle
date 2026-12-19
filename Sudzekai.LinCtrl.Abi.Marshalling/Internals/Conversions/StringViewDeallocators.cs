using Sudzekai.LinCtrl.Abi.Primitives;
using DotNetMarshal = System.Runtime.InteropServices.Marshal;

namespace Sudzekai.LinCtrl.Abi.Marshalling.Internals.Conversions
{
    internal static class StringViewDeallocators
    {
        public static void FreeStringView(StringView source)
            => DotNetMarshal.FreeCoTaskMem(source.Address);

        public static void RegisterAll()
        {
            Converter.RegisterFreeDelegate<StringView>(FreeStringView);
        }
    }
}
