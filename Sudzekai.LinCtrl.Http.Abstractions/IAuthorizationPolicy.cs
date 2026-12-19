namespace Sudzekai.LinCtrl.Http.Abstractions
{
    public interface IAuthorizationPolicy
    {
        IReadOnlyList<string> Roles { get; }
    }
}
