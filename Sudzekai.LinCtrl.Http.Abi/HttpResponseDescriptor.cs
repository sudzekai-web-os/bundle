using Sudzekai.LinCtrl.Abi.Primitives;
using System.Runtime.InteropServices;

namespace Sudzekai.LinCtrl.Http.Abi
{
    [StructLayout(LayoutKind.Sequential)]
    public struct HttpResponseDescriptor(
        StringView data, 
        StringView contentType, 
        int statusCode)
    {
        public StringView Data = data;
        public StringView ContentType = contentType;
        public int StatusCode = statusCode;
    }
}
