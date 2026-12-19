namespace Sudzekai.LinCtrl.Http.Abstractions
{
    public interface IHttpRequest
    {
        string Method { get; }
        
        string Path { get; }
        
        string Protocol { get; }
        
        string Scheme { get; }


        IReadOnlyDictionary<string, string[]> Headers { get; }
        
        IReadOnlyDictionary<string, string[]> Query { get; }
        
        IReadOnlyDictionary<string, string> RouteValues { get; }
        
        IReadOnlyDictionary<string, string> Cookies { get; }


        string? ContentType { get; }

        long? ContentLength { get; }

        byte[] Body { get; }


        CancellationToken CancellationToken { get; }
    }
}
