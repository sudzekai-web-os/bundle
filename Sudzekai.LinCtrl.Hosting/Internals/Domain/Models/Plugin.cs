using Sudzekai.LinCtrl.Hosting.Internals.Domain.Types.Enums;

namespace Sudzekai.LinCtrl.Hosting.Internals.Domain.Models
{
    internal class Plugin
    {
        private readonly List<string> _errors = [];

        public Plugin(
            string dirPath,
            PluginManifest manifest)
        {
            DirectoryPath = dirPath;
            Manifest = manifest;
        }

        public Guid Id { get; } = Guid.NewGuid();

        public string CompactId
        {
            get
            {
                var idStr = Id.ToString();

                return $"{idStr[..4]}..{idStr[^4..]}";
            }
        }

        public string DirectoryPath { get; }

        public PluginManifest Manifest { get; }

        public nint? Handle { get; private set; }

        public PluginVTable? VTable { get; private set; }

        public IReadOnlyList<string> Errors => field ??= _errors.AsReadOnly();

        public bool IsDisabled
        {
            get;
            private set
            {
                if (field == value)
                    return;

                field = value;


                var handler = field ? Disabled : Enabled;

                handler?.Invoke(this, EventArgs.Empty);
            }
        } = false;

        public PluginLifetime Lifetime
        {
            get;
            private set
            {
                if (Lifetime == value)
                    return;

                field = value;
                LifetimeChanged?.Invoke(this, field);
            }
        } = PluginLifetime.Unloaded;

        public void SetVTable(PluginVTable vTable)
            => VTable = vTable;

        public void ClearVTable()
            => VTable = null;

        public void ClearErrors()
            => _errors.Clear();

        public void AddError(string error)
        {
            _errors.Add(error);
            ErrorAdded.Invoke(this, error);
        }

        public void SetLifetime(PluginLifetime lifetime)
            => Lifetime = lifetime;

        public void Disable()
            => IsDisabled = true;

        public void Enable()
            => IsDisabled = false;

        public void SetHandle(nint handle)
            => Handle = handle;

        public event EventHandler<PluginLifetime>? LifetimeChanged;

        public event EventHandler? Enabled;

        public event EventHandler? Disabled;

        public event EventHandler<string>? ErrorAdded;
    }
}
