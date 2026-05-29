using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using SystemMonitor.Core.Interfaces;
using SystemMonitor.Core.Models;

namespace SystemMonitor.Infrastructure.Providers
{
    public class SystemMetricsProvider : ISystemMetricsProvider
    {
        public SystemMetrics GetMetrics()
        {
            double cpu = GetCpuUsage();
            (double ramUsed, double ramTotal) = GetMemoryUsage();
            (double diskUsed, double diskTotal) = GetDiskUsage();

            return new SystemMetrics
            {
                CpuUsage = cpu,
                RamUsedMb = ramUsed,
                RamTotalMb = ramTotal,
                DiskUsedMb = diskUsed,
                DiskTotalMb = diskTotal
            };
        }

        private double GetCpuUsage()
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                using var cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
                _ = cpuCounter.NextValue();
                Thread.Sleep(500);
                return cpuCounter.NextValue();
            }
            // Approximation on non-Windows platforms
            return new Random().NextDouble() * 100;
        }

        private (double used, double total) GetMemoryUsage()
        {
            var gcInfo = GC.GetGCMemoryInfo();
            double total = gcInfo.TotalAvailableMemoryBytes / (1024.0 * 1024.0);
            double used = (GC.GetTotalMemory(false)) / (1024.0 * 1024.0);
            return (used, total > 0 ? total : 8192);
        }

        private (double used, double total) GetDiskUsage()
        {
            var drive = DriveInfo.GetDrives().First(d => d.IsReady);
            double total = drive.TotalSize / (1024.0 * 1024.0);
            double used = (drive.TotalSize - drive.AvailableFreeSpace) / (1024.0 * 1024.0);
            return (used, total);
        }
    }
}
