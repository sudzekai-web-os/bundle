using System.Runtime.InteropServices;

namespace Sudzekai.LinCtrl.Http.Abi
{
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct HttpHandlerDescriptor(
        HttpRateLimitingPolicy route,
        HttpRateLimitingPolicy method,
        HttpRateLimitingPolicy rateLimiting,
        AuthorizationPolicy authorization,
        HttpRequestHandleDelegate handle)
    {
        public readonly HttpRoutePolicy Route = route;
        public readonly HttpMethodPolicy Method = method;
        public readonly HttpRateLimitingPolicy RateLimiting = rateLimiting;
        public readonly AuthorizationPolicy Authorization = authorization;
        public readonly HttpRequestHandleDelegate Handle = handle;
    }
}
