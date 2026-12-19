namespace Sudzekai.LinCtrl.Http.Abstractions
{
    public interface IHttpResponse
    {
        object? Data { get; }
        
        string ContentType { get; }

        int StatusCode { get; }
    }
}
