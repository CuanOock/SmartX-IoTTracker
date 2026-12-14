using SmartX.Api.Models;
using SmartX.Dashboard.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace SmartX.Dashboard.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;

    public ApiService()
    {
        _httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5018/api/") };

        if (!string.IsNullOrEmpty(SessionManager.AuthToken))
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", SessionManager.AuthToken);
        }
    }


    public async Task<List<Sensor>> GetSensorsAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Sensor>>("sensors") ?? new List<Sensor>();
    }

    public async Task<List<TelemetryRecord>> GetTelemetryAsync(Guid sensorId)
    {
        return await _httpClient.GetFromJsonAsync<List<TelemetryRecord>>($"telemetry/sensor/{sensorId}") ?? new List<TelemetryRecord>();
    }

    public async Task CreateSensorAsync(Sensor sensor, string? filePath)
    {
        using var content = new MultipartFormDataContent();

        content.Add(new StringContent(sensor.MacAddress), "MacAddress");
        content.Add(new StringContent(sensor.DeploymentLocation), "DeploymentLocation");
        content.Add(new StringContent(sensor.Category), "Category");

        if (!string.IsNullOrWhiteSpace(filePath) && File.Exists(filePath))
        {
            var fileBytes = await File.ReadAllBytesAsync(filePath);
            var fileContent = new ByteArrayContent(fileBytes);
            content.Add(fileContent, "File", Path.GetFileName(filePath));
        }

        var response = await _httpClient.PostAsync("sensors", content);
        response.EnsureSuccessStatusCode();
    }

    public async Task<List<Sensor>> GetLiveDevicesAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Sensor>>("command/live-devices") ?? new List<Sensor>();
    }

    public async Task<List<Guid>> GetActiveAlertsAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Guid>>("command/alerts") ?? new List<Guid>();
    }

    public async Task<List<TelemetryRecord>> GetHistoryAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<TelemetryRecord>>("command/history") ?? new List<TelemetryRecord>();
    }

    public async Task IssueCommandAsync(ManualCommand command)
    {
        var response = await _httpClient.PostAsJsonAsync("command/issue", command);
        response.EnsureSuccessStatusCode();
    }

    public async Task UndoLastCommandAsync()
    {
        var response = await _httpClient.PostAsync("command/undo", null);
        response.EnsureSuccessStatusCode();
    }
    public async Task<int> BulkUploadSensorsAsync(string filePath)
    {
        using var content = new MultipartFormDataContent();
        var fileBytes = await File.ReadAllBytesAsync(filePath);
        var fileContent = new ByteArrayContent(fileBytes);
        content.Add(fileContent, "file", Path.GetFileName(filePath));

        var response = await _httpClient.PostAsync("sensors/bulk-upload", content);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<BulkUploadResult>();
        return result?.Count ?? 0;
    }

    public class BulkUploadResult
    {
        public int Count { get; set; }
    }
    public async Task LogSearchAsync(string query)
    {
        await _httpClient.PostAsJsonAsync("predictive/log-search", query);
    }

    public async Task<List<PredictiveInsight>> GetInsightsAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<PredictiveInsight>>("predictive/insights") ?? new List<PredictiveInsight>();
    }
    public async Task PowerOnSensorAsync(Guid id)
    {
        var response = await _httpClient.PostAsync($"command/power-on/{id}", null);
        response.EnsureSuccessStatusCode();
    }
    public async Task<List<Guid>> GetOfflineSensorsAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Guid>>("command/offline") ?? new List<Guid>();
    }
    public async Task LogAlertAsync(Guid id)
    {
        var response = await _httpClient.PostAsync($"command/log-alert/{id}", null);
        response.EnsureSuccessStatusCode();
    }
    public async Task<List<TelemetryRecord>> GetHistoricalRangeAsync(DateTime start, DateTime end)
    {
        
        string startStr = start.ToString("yyyy-MM-ddTHH:mm:ss");
        string endStr = end.ToString("yyyy-MM-ddTHH:mm:ss");
        return await _httpClient.GetFromJsonAsync<List<TelemetryRecord>>($"topology/historical-range?start={startStr}&end={endStr}") ?? new List<TelemetryRecord>();
    }

    public async Task<MeshGraphResponse> GetMeshGraphAsync()
    {
        return await _httpClient.GetFromJsonAsync<MeshGraphResponse>("topology/graph") ?? new MeshGraphResponse();
    }

    public async Task<List<string>> GetBfsPathAsync(string start, string target)
    {
        return await _httpClient.GetFromJsonAsync<List<string>>($"topology/route-bfs/{start}/{target}") ?? new List<string>();
    }

    public async Task<List<string>> GetDfsReachableAsync(string start)
    {
        return await _httpClient.GetFromJsonAsync<List<string>>($"topology/dfs/{start}") ?? new List<string>();
    }

    public async Task<List<MeshEdgeDto>> GetMstAsync(string start)
    {
        return await _httpClient.GetFromJsonAsync<List<MeshEdgeDto>>($"topology/mst/{start}") ?? new List<MeshEdgeDto>();
    }
}