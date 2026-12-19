namespace Sudzekai.LinCtrl.Http.Abstractions
{
    public interface IHttpHandler : IAsyncDisposable
    {
        IHttpRoutePolicy Route { get; }

        IHttpMethodPolicy Method { get; }

        IHttpRateLimitingPolicy RateLimiting { get; }

        IAuthorizationPolicy Authorization { get; }

        IHttpHandlerMetadata Metadata { get; }

        Task<IHttpResponse> HandleAsync(IHttpRequest request);
    }
}
