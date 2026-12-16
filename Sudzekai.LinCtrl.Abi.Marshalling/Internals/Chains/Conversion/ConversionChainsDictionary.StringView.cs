using Sudzekai.LinCtrl.Abi.Marshalling.Objects;
using System.Text;
using DotNetMarshal = System.Runtime.InteropServices.Marshal;

namespace Sudzekai.LinCtrl.Abi.Marshalling.Internals.Chains.Conversion
{
    internal static partial class ConversionChainsDictionary
    {
        private static readonly ConversionChain<string, StringView> String
            = new(StringViewToString, StringToView);

        private static StringView StringToView(string source)
        {
            ArgumentNullException.ThrowIfNull(source);

            int length = Encoding.UTF8.GetByteCount(source);

            return new StringView(
                DotNetMarshal.StringToCoTaskMemUTF8(source),
                length);
        }

        private static string StringViewToString(StringView source)
        {
            if (source.Length == 0)
                return string.Empty;

            return DotNetMarshal.PtrToStringUTF8(
                source.Address,
                source.Length);
        }
    }
}