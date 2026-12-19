namespace Sudzekai.LinCtrl.Http.Abstractions
{
    public interface IHttpRateLimitingPolicy
    {
        string Policy { get; }
    }
}
