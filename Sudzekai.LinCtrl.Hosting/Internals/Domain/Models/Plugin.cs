using Sudzekai.LinCtrl.Hosting.Internals.Domain.Types.Enums;

namespace Sudzekai.LinCtrl.Hosting.Internals.Domain.Models
{
    public class Plugin
    {
        public Guid Id { get; } = Guid.NewGuid();

        private readonly List<string> _errors = [];

        public Plugin(
            string fullPath,
            PluginManifest manifest)
        {
            FullPath = fullPath;
            Manifest = manifest;
        }

        public string FullPath { get; }

        public PluginManifest Manifest { get; }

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

        public event EventHandler<PluginLifetime>? LifetimeChanged;

        public event EventHandler? Enabled;

        public event EventHandler? Disabled;

        public event EventHandler<string>? ErrorAdded;
    }
}
