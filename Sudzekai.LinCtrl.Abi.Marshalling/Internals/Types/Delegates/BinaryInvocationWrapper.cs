using System.Runtime.InteropServices;

namespace Sudzekai.LinCtrl.Abi.Marshalling.Internals.Types.Delegates
{
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal unsafe delegate int BinaryInvocationWrapper(void* arg0, void* arg1);
}
