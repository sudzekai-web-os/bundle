using DotNetMarshal = System.Runtime.InteropServices.Marshal;

namespace Sudzekai.LinCtrl.Abi.Marshalling.Internals.Chains.Conversion
{
    internal static class DeallocatorsDictionary
    {
        public static void FreeStringView(StringView source)
            => DotNetMarshal.FreeCoTaskMem(source.Address);

        public static unsafe void FreeStringArrayView(
            StringArrayView source)
        {
            for (int i = 0; i < source.Count; i++)
                FreeStringView(source.Array[i]);

            DotNetMarshal.FreeCoTaskMem((nint)source.Array);
        }

        public static void RegisterAll()
        {
            Converter.AddFreeDelegate<StringView>(FreeStringView);
            Converter.AddFreeDelegate<StringArrayView>(FreeStringArrayView);
        }
    }
}
