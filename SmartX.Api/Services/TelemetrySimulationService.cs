using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using SmartX.Api.Models;
using SmartX.Api.Models.Telemetry;
using SmartX.Api.Models.Telemetry.DTOs;

namespace SmartX.Api.Services;

public class TelemetrySimulationService : BackgroundService
{
    private readonly DeviceStateManager _stateManager;
    private readonly Random _random = new();
    private readonly HttpClient _httpClient;

    public TelemetrySimulationService(DeviceStateManager stateManager)
    {
        _stateManager = stateManager;
        _httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5018/") };
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(5000, stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(2000, stoppingToken);

            var devices = _stateManager.LiveDevices.Values.ToList();
            if (devices.Any())
            {
                var device = devices[_random.Next(devices.Count)];

                if (_stateManager.OfflineSensors.Contains(device.Id)) continue;

                bool isPumpOn = _stateManager.PumpStates.GetValueOrDefault(device.Id, false);

                int value;
                if (isPumpOn)
                {
                    value = _random.Next(75, 95);
                }
                else if (device.MacAddress == "00:1B:44:11:3A:B7")
                {
                    value = _random.Next(10, 30);
                }
                else
                {
                    value = _random.Next(10, 85);
                }

                var packet = new TelemetryPacket<EnvironmentalDTO>
                {
                    SensorId = device.Id,
                    Timestamp = DateTime.UtcNow,
                    DTO = new EnvironmentalDTO
                    {
                        SoilMoisture = value,
                        Temperature = _random.Next(15, 30),
                        Humidity = _random.Next(40, 80)
                    }
                };

                try
                {
                    await _httpClient.PostAsJsonAsync("api/telemetry/environmental", packet, stoppingToken);
                }
                catch { }
            }
        }
    }
}