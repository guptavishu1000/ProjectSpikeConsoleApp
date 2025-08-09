using PluginContracts;
using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;

public class ApiPostPlugin : IMonitorPlugin
{
    private readonly string apiUrl;

    public ApiPostPlugin()
    {
        var config = JsonSerializer.Deserialize<ApiConfig>(File.ReadAllText("apiSettings.json"));
        apiUrl = config.ApiUrl;
    }

    public async void OnDataReceived(SystemMetrics metrics)
    {
        var payload = new
        {
            cpu = metrics.CpuPercent,
            ram_used = metrics.RamUsedMB,
            disk_used = metrics.DiskUsedMB
        };

        using var client = new HttpClient();
        var json = JsonSerializer.Serialize(payload);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        try
        {
            var response = await client.PostAsync(apiUrl, content);
            var body = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"[API POST] {response.StatusCode} - {body}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[API POST ERROR] {ex.Message}");
        }
    }

    private class ApiConfig
    {
        public string ApiUrl { get; set; }
    }
}
