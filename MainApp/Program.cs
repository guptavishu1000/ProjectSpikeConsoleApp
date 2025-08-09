using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;
using PluginContracts;

namespace MainApp
{
    class Program
    {
        static async Task Main()
        {
            var config = JsonSerializer.Deserialize<AppConfig>(File.ReadAllText("appsettings.json"));

            var plugins = LoadPlugins(AppContext.BaseDirectory);
            Console.WriteLine($"Loaded {plugins.Count} plugins.");

            while (true)
            {
                var metrics = GetSystemMetrics();
                Console.WriteLine($"CPU: {metrics.CpuPercent:F2}%, RAM: {metrics.RamUsedMB:F0}/{metrics.RamTotalMB:F0} MB, Disk: {metrics.DiskUsedMB:F0}/{metrics.DiskTotalMB:F0} MB");

                foreach (var plugin in plugins)
                {
                    Console.WriteLine($"Sending data to plugin: {plugin.GetType().Name}");
                    plugin.OnDataReceived(metrics);
                }

                await Task.Delay(config.IntervalSeconds * 1000);
            }
        }

        static SystemMetrics GetSystemMetrics()
        {
            // CPU Usage
            var cpuUsage = GetCpuUsage();

            // RAM Usage
            var totalMem = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes / 1024.0 / 1024;
            var usedMem = totalMem - (GC.GetGCMemoryInfo().TotalAvailableMemoryBytes / 1024.0 / 1024);

            // Disk Usage (C: or root /)
            var drive = DriveInfo.GetDrives().First(d => d.IsReady);
            var totalDisk = drive.TotalSize / 1024.0 / 1024;
            var usedDisk = (drive.TotalSize - drive.AvailableFreeSpace) / 1024.0 / 1024;

            return new SystemMetrics
            {
                CpuPercent = cpuUsage,
                RamUsedMB = usedMem,
                RamTotalMB = totalMem,
                DiskUsedMB = usedDisk,
                DiskTotalMB = totalDisk
            };
        }

        static double GetCpuUsage()
        {
            using var process = Process.GetCurrentProcess();
            var startCpu = process.TotalProcessorTime;
            var startTime = DateTime.UtcNow;
            Task.Delay(500).Wait(); // short sample interval
            var endCpu = process.TotalProcessorTime;
            var endTime = DateTime.UtcNow;

            var cpuUsedMs = (endCpu - startCpu).TotalMilliseconds;
            var totalMsPassed = (endTime - startTime).TotalMilliseconds;
            var cpuUsageTotal = cpuUsedMs / (Environment.ProcessorCount * totalMsPassed) * 100;

            return cpuUsageTotal;
        }

        static List<IMonitorPlugin> LoadPlugins(string folder)
        {
            var plugins = new List<IMonitorPlugin>();
            if (!Directory.Exists(folder))
                return plugins;

            foreach (var file in Directory.GetFiles(folder, "*.dll"))
            {
                var asm = Assembly.LoadFrom(file);
                var types = asm.GetTypes().Where(t => typeof(IMonitorPlugin).IsAssignableFrom(t) && !t.IsInterface);
                foreach (var t in types)
                {
                    if (Activator.CreateInstance(t) is IMonitorPlugin plugin)
                        plugins.Add(plugin);
                }
            }
            return plugins;
        }
    }

    public class AppConfig
    {
        public int IntervalSeconds { get; set; }
    }
}
