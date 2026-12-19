namespace Sudzekai.LinCtrl.Http.Abstractions
{
    public interface IHttpRequestMetadata
    {
        bool Required { get; }

        IReadOnlyList<IHttpContentMetadata> Content { get; }

        string? Description { get; }
    }
}
