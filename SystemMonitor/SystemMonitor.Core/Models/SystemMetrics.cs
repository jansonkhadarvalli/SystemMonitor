using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemMonitor.Core.Models
{
    public class SystemMetrics
    {
        public double CpuUsage { get; set; }
        public double RamUsedMb { get; set; }
        public double RamTotalMb { get; set; }
        public double DiskUsedMb { get; set; }
        public double DiskTotalMb { get; set; }
    }
}
