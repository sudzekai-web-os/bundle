namespace Sudzekai.LinCtrl.Http.Abstractions
{
    public interface IHttpHandlerMetadata
    {
        string? Summary { get; }

        string? Description { get; }
        
        string? OperationId { get; }

        IHttpRequestMetadata? Request { get; }

        IReadOnlyList<IHttpResponseMetadata> Responses { get; }
    }
}
