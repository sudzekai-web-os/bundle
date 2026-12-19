namespace Sudzekai.LinCtrl.Http.Abstractions
{
    public interface IHttpResponseMetadata
    {
        int StatusCode { get; }

        IReadOnlyList<IHttpContentMetadata> Content { get; }

        string? Description { get; }
    }
}
