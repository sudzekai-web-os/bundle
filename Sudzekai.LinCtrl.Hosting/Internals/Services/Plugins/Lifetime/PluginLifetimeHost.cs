using Microsoft.Extensions.Logging;
using Sudzekai.LinCtrl.Hosting.Internals.Domain.Models;
using Sudzekai.LinCtrl.Hosting.Internals.Domain.Types.Enums;

namespace Sudzekai.LinCtrl.Hosting.Internals.Services.Plugins.Lifetime
{
    internal sealed class PluginLifetimeHost(
        ILogger<PluginLifetimeHost> logger)
    {
        private readonly List<Plugin> _plugins = [];

        public IReadOnlyList<Plugin> Plugins => field ??= _plugins.AsReadOnly();

        public event EventHandler<PluginLifetime>? PluginLifetimeChanged;

        public void AddPlugin(Plugin plugin)
        {
            _plugins.Add(plugin);

            plugin.LifetimeChanged += OnPluginLifetimeChanged;

            logger.LogInformation(
                "Started tracking plugin {CompactId}:{Name}",
                plugin.CompactId,
                plugin.Manifest.Name);
        }

        private void OnPluginLifetimeChanged(
            object? sender,
            PluginLifetime lifetime)
        {
            if (sender is not Plugin plugin)
                throw new InvalidOperationException(
                    "Event sender is not a plugin");

            logger.LogDebug(
                "Plugin {CompactId}:{Name} lifetime state changed to {NewState}",
                plugin.CompactId,
                plugin.Manifest.Name,
                lifetime);

            PluginLifetimeChanged?.Invoke(plugin, lifetime);
        }
    }
}