using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using SmartX.Api.Models;

namespace SmartX.Api.Services;

public class TelemetryProcessorService : BackgroundService
{
    private readonly DeviceStateManager _stateManager;

    public TelemetryProcessorService(DeviceStateManager stateManager)
    {
        _stateManager = stateManager;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            
            if (_stateManager.CriticalQueue.TryDequeue(out var criticalRecord, out _))
            {
                ProcessRecord(criticalRecord);
                await Task.Delay(50, stoppingToken);
            }
            
            else if (_stateManager.StandardQueue.TryDequeue(out var standardRecord))
            {
                ProcessRecord(standardRecord);
                await Task.Delay(50, stoppingToken);
            }
            else
            {
                await Task.Delay(500, stoppingToken);
            }
        }
    }

    private void ProcessRecord(TelemetryRecord record)
    {
        _stateManager.AddToHistory(record);
    }
}