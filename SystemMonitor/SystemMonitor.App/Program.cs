using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemMonitor.Core.Interfaces;
using SystemMonitor.Core.Services;
using SystemMonitor.Infrastructure.Config;
using SystemMonitor.Infrastructure.Providers;
using SystemMonitor.Plugins;

// Load settings
var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

var settings = config.GetSection("AppSettings").Get<AppSettings>();

// Init dependencies
ISystemMetricsProvider metricsProvider = new SystemMetricsProvider();
var plugins = new List<IMonitorPlugin>
{
    new FileLoggerPlugin(settings.FileLogPath),
    new ApiLoggerPlugin(settings.ApiUrl)
};

// Run
var service = new MetricsService(metricsProvider, plugins);
Console.WriteLine("System Monitor started...");
var cts = new CancellationTokenSource();
await service.RunAsync(settings.IntervalSeconds, cts.Token);
