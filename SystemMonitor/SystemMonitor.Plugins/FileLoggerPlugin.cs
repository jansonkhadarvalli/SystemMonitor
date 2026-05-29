using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemMonitor.Core.Interfaces;
using SystemMonitor.Core.Models;

namespace SystemMonitor.Plugins
{
    public class FileLoggerPlugin : IMonitorPlugin
    {
        private readonly string _filePath;
        public FileLoggerPlugin(string filePath) => _filePath = filePath;

        public async Task OnMetricsCollectedAsync(SystemMetrics metrics)
        {
            var entry = $"{DateTime.Now}: CPU={metrics.CpuUsage:F2}% RAM={metrics.RamUsedMb:F0}/{metrics.RamTotalMb:F0}MB Disk={metrics.DiskUsedMb:F0}/{metrics.DiskTotalMb:F0}MB";
            await File.AppendAllTextAsync(_filePath, entry + Environment.NewLine + Environment.NewLine);
        }
    }
}
