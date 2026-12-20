namespace Sudzekai.LinCtrl.Core.Types.Enums
{
    public enum DelegateResult : int
    {
        Success = 0,
        Failure = 1,
        InvalidArgument = 2,
        InvalidState = 3,
        NotSupported = 4,
        Cancelled = 5,
        IncompatibleAbiVersion = 6,
        InternalError = 7
    }
}
