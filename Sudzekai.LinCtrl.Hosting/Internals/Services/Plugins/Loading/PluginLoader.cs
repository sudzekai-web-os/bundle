using Microsoft.Extensions.Logging;
using Sudzekai.LinCtrl.Abi.Marshalling;
using Sudzekai.LinCtrl.Core;
using Sudzekai.LinCtrl.Core.Types.Enums;
using Sudzekai.LinCtrl.Hosting.Internals.Domain.Models;
using Sudzekai.LinCtrl.Hosting.Internals.Domain.Types.Enums;
using Sudzekai.LinCtrl.Hosting.Internals.Services.Plugins.Lifetime;
using Sudzekai.LinCtrl.Plugin.Abi;
using System.Runtime.InteropServices;


namespace Sudzekai.LinCtrl.Hosting.Internals.Services.Plugins.Loading
{
    using Marshal = LinCtrl.Abi.Marshalling.Marshal;
    using Plugin = Domain.Models.Plugin;

    internal class PluginLoader
    {
        private readonly ILogger<PluginLoader> _logger;

        public PluginLoader(
            PluginLifetimeHost host,
            ILogger<PluginLoader> logger)
        {
            _logger = logger;
            host.PluginLifetimeChanged += OnPluginLifetimeChanged;
        }

        public void OnPluginLifetimeChanged(object? sender, PluginLifetime lifetime)
        {
            if (lifetime != PluginLifetime.Loading)
                return;

            if (sender is Plugin plugin)
                LoadPlugin(plugin);

            else throw new InvalidOperationException("Event sender is not a plugin");
        }

        private unsafe void LoadPlugin(Plugin plugin)
        {
            _logger.LogInformation("Started loading plugin {CompactId}:{Name}", plugin.CompactId, plugin.Manifest.Name);

            if (plugin.IsDisabled)
                return;

            nint handle;

            try
            {
                handle = NativeLibrary.Load(Path.Combine(plugin.DirectoryPath, plugin.Manifest.EntryPoint));
            }
            catch (Exception ex)
            {
                FailLoading(plugin, ex);
                return;
            }

            if (!NativeLibrary.TryGetExport(handle, LinCtrlMetadata.PluginEntryPointExport, out nint address))
            {
                FailLoading(plugin, $"Cannot find {LinCtrlMetadata.PluginEntryPointExport} export");
                NativeLibrary.Free(handle);
                return;
            }

            var entryPointDelegate = (PluginEntryPointDelegatePointer)address;

            var pluginDescriptorPointer = Marshal.Alloc(new PluginVTableDescriptor());

            var result = (DelegateResult)entryPointDelegate(HostVTable.VTable.Descriptor, pluginDescriptorPointer);

            if (result != DelegateResult.Success)
            {
                FailLoading(plugin, $"Entry point failed: {result}");
                NativeLibrary.Free(handle);
                return;
            }

            if (pluginDescriptorPointer.Reference.Version != LinCtrlMetadata.AbiVersion)
            {
                FailLoading(plugin, $"Incompatible ABI version: expected {LinCtrlMetadata.AbiVersion}, received {pluginDescriptorPointer.Reference.Version}");
                NativeLibrary.Free(handle);
                return;
            }

            var pluginVTable = Converter.ToManaged<PluginVTable, PluginVTableDescriptor>(pluginDescriptorPointer.Reference);

            plugin.SetHandle(handle);
            plugin.SetVTable(pluginVTable);
            plugin.SetLifetime(PluginLifetime.Loaded);
        }

        private void FailLoading(Plugin plugin, Exception ex)
        {
            _logger.LogError("Exception while loading plugin {CompactId}:{Name}: {Message}", plugin.CompactId, plugin.Manifest.Name, ex.Message);
            plugin.SetLifetime(PluginLifetime.Faulted);
            plugin.AddError(ex.Message);
        }

        private void FailLoading(Plugin plugin, string message)
        {
            _logger.LogError("Exception while loading plugin {CompactId}:{Name}: {Message}", plugin.CompactId, plugin.Manifest.Name, message);
            plugin.SetLifetime(PluginLifetime.Faulted);
            plugin.AddError(message);
        }
    }
}
