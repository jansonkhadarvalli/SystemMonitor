using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemMonitor.Infrastructure.Config
{
    public class AppSettings
    {
        public int IntervalSeconds { get; set; }
        public string ApiUrl { get; set; } = string.Empty;
        public string FileLogPath { get; set; } = "metrics.log";
    }
}
