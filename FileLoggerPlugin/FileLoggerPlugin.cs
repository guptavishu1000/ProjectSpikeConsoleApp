using PluginContracts;
using System;
using System.IO;

public class FileLoggerPlugin : IMonitorPlugin
{
    private readonly string logPath = "system_metrics.log";

    public void OnDataReceived(SystemMetrics metrics)
    {
        var line = $"{DateTime.Now}, CPU: {metrics.CpuPercent:F2}%, RAM: {metrics.RamUsedMB:F0}/{metrics.RamTotalMB:F0} MB, Disk: {metrics.DiskUsedMB:F0}/{metrics.DiskTotalMB:F0} MB";
        File.AppendAllText(logPath, line + Environment.NewLine);
    }
}
