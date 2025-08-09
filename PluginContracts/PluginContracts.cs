namespace PluginContracts
{
    public interface IMonitorPlugin
    {
        void OnDataReceived(SystemMetrics metrics);
    }

    public class SystemMetrics
    {
        public double CpuPercent { get; set; }
        public double RamUsedMB { get; set; }
        public double RamTotalMB { get; set; }
        public double DiskUsedMB { get; set; }
        public double DiskTotalMB { get; set; }
    }
}
