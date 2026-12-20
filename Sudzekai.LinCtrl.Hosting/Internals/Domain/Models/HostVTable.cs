using Sudzekai.LinCtrl.Abi;
using Sudzekai.LinCtrl.Abi.Marshalling;
using Sudzekai.LinCtrl.Hosting.Abi;

namespace Sudzekai.LinCtrl.Hosting.Internals.Domain.Models
{
    internal class HostVTable
    {
        private HostVTable()
        {
            var descriptor = Converter.ToUnmanaged<HostVTable, HostVTableDescriptor>(this);
            var allocated = Marshal.Alloc(descriptor);
            Descriptor = allocated;
        }

        public static HostVTable VTable { get; } = new();

        public Descriptor<HostVTableDescriptor> Descriptor { get; }
    }
}
