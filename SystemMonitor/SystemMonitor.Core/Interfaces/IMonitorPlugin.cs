using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemMonitor.Core.Models;

namespace SystemMonitor.Core.Interfaces
{
    public interface IMonitorPlugin
    {
        Task OnMetricsCollectedAsync(SystemMetrics metrics);
    }
}
