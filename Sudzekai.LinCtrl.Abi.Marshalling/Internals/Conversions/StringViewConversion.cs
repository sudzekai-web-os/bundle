using Sudzekai.LinCtrl.Abi.Marshalling.Chains;
using Sudzekai.LinCtrl.Abi.Primitives;
using System.Text;
using DotNetMarshal = System.Runtime.InteropServices.Marshal;

namespace Sudzekai.LinCtrl.Abi.Marshalling.Internals.Conversions
{
    internal static class StringViewConversion
    {
        private static readonly ConversionChain<string, StringView> String
            = new(StringViewToString, StringToView);

        public static void RegisterAll() => Converter.RegisterConversionChain(String);

        public static StringView StringToView(string source)
        {
            ArgumentNullException.ThrowIfNull(source);

            int length = Encoding.UTF8.GetByteCount(source);

            return new StringView(
                DotNetMarshal.StringToCoTaskMemUTF8(source),
                length);
        }

        public static string StringViewToString(StringView source)
        {
            if (source.Length == 0)
                return string.Empty;

            return DotNetMarshal.PtrToStringUTF8(
                source.Address,
                source.Length);
        }
    }
}
