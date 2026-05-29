using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemMonitor.Core.Interfaces;

namespace SystemMonitor.Core.Services
{
    public class MetricsService
    {
        private readonly ISystemMetricsProvider _provider;
        private readonly IEnumerable<IMonitorPlugin> _plugins;

        public MetricsService(ISystemMetricsProvider provider, IEnumerable<IMonitorPlugin> plugins)
        {
            _provider = provider;
            _plugins = plugins;
        }

        public async Task RunAsync(int intervalSeconds, CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    var metrics = _provider.GetMetrics();
                    Console.WriteLine($"CPU: {metrics.CpuUsage:F2}% | RAM: {metrics.RamUsedMb:F0}/{metrics.RamTotalMb:F0} MB | " +
                                      $"Disk: {metrics.DiskUsedMb:F0}/{metrics.DiskTotalMb:F0} MB");
                    Console.WriteLine();

                    foreach (var plugin in _plugins)
                    {
                        await plugin.OnMetricsCollectedAsync(metrics);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
                await Task.Delay(intervalSeconds * 1000, cancellationToken);
            }
        }
    }
}
