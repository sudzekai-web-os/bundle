using Sudzekai.LinCtrl.Abi.Collections;
using Sudzekai.LinCtrl.Abi.Delegates;
using Sudzekai.LinCtrl.Abi.Primitives;
using System.Runtime.InteropServices;

namespace Sudzekai.LinCtrl.Http.Abi
{
    [StructLayout(LayoutKind.Sequential)]
    public struct HttpRequestDescriptor(
        StringView method, 
        StringView path, 
        StringView protocol, 
        StringView scheme, 
        ArrayView<KeyValuePairView<StringView, ArrayView<StringView>>> headers, 
        ArrayView<KeyValuePairView<StringView, ArrayView<StringView>>> query, 
        ArrayView<KeyValuePairView<StringView, StringView>> routeValues, 
        ArrayView<KeyValuePairView<StringView, StringView>> cookies, 
        StringView contentType, 
        int contentLength, 
        ArrayView<byte> body)
    {
        public readonly StringView Method = method;
        public readonly StringView Path = path;
        public readonly StringView Protocol = protocol;
        public readonly StringView Scheme = scheme;

        public readonly ArrayView<KeyValuePairView<StringView, ArrayView<StringView>>> Headers = headers;
        public readonly ArrayView<KeyValuePairView<StringView, ArrayView<StringView>>> Query = query;
        public readonly ArrayView<KeyValuePairView<StringView, StringView>> RouteValues = routeValues;
        public readonly ArrayView<KeyValuePairView<StringView, StringView>> Cookies = cookies;

        public readonly StringView ContentType = contentType;
        public readonly int ContentLength = contentLength;
        public readonly ArrayView<byte> Body = body;

        public DelegateDescriptor CancellationRequested;

        public void SetCancellationDelegate(DelegateDescriptor cancellationRequested)
            => CancellationRequested = cancellationRequested;
    }
}
