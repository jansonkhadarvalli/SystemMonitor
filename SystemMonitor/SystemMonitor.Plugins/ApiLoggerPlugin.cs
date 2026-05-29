using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using SystemMonitor.Core.Interfaces;
using SystemMonitor.Core.Models;

namespace SystemMonitor.Plugins
{
    public class ApiLoggerPlugin : IMonitorPlugin
    {
        private readonly HttpClient _httpClient;
        private readonly string _url;

        public ApiLoggerPlugin(string url)
        {
            _httpClient = new HttpClient();
            _url = url;
        }

        public async Task OnMetricsCollectedAsync(SystemMetrics metrics)
        {
            var payload = new
            {
                cpu = metrics.CpuUsage,
                ram_used = metrics.RamUsedMb,
                ram_total = metrics.RamTotalMb,
                disk_used = metrics.DiskUsedMb,
                disk_total = metrics.DiskTotalMb
            };

            try
            {
                await _httpClient.PostAsJsonAsync(_url, payload);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"API Plugin error: {ex.Message}");
            }
        }
    }
}
