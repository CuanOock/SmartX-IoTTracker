using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using SmartX.Api.Models;

namespace SmartX.Api.Services;

public class DeviceStateManager
{
    public ConcurrentDictionary<string, Sensor> LiveDevices { get; } = new();
    public Queue<TelemetryRecord> StandardQueue { get; } = new();
    public PriorityQueue<TelemetryRecord, int> CriticalQueue { get; } = new();
    public Stack<ManualCommand> CommandHistory { get; } = new();
    public SortedDictionary<DateTime, TelemetryRecord> HistoricalLogs { get; } = new();
    public HashSet<Guid> ActiveAlerts { get; } = new();
    public HashSet<Guid> OfflineSensors { get; } = new();
    public ConcurrentDictionary<Guid, bool> PumpStates { get; } = new();
    public List<string> SearchHistory { get; } = new();
    public ConcurrentDictionary<Guid, int> ManualAlertCounts { get; } = new();

    private readonly object _historyLock = new();
    private readonly object _alertsLock = new();
    private readonly object _offlineLock = new();
    private readonly object _searchLock = new();

    public void RegisterDevice(Sensor sensor) => LiveDevices[sensor.MacAddress] = sensor;

    public void PowerOn(Guid sensorId)
    {
        lock (_offlineLock) OfflineSensors.Remove(sensorId);
        lock (_alertsLock) ActiveAlerts.Remove(sensorId);
        PumpStates[sensorId] = false;
    }

    public void SetOffline(Guid sensorId)
    {
        lock (_offlineLock) OfflineSensors.Add(sensorId);
        lock (_alertsLock) ActiveAlerts.Add(sensorId);
        ManualAlertCounts.AddOrUpdate(sensorId, 1, (key, oldValue) => oldValue + 1);
        PumpStates[sensorId] = false;
    }

    public void LogSearch(string query)
    {
        if (string.IsNullOrWhiteSpace(query)) return;
        lock (_searchLock)
        {
            SearchHistory.Add(query.ToLower());
            if (SearchHistory.Count > 50) SearchHistory.RemoveAt(0);
        }
    }

    public List<Guid> GetOfflineSensors() { lock (_offlineLock) return OfflineSensors.ToList(); }
    public List<Guid> GetActiveAlerts() { lock (_alertsLock) return ActiveAlerts.ToList(); }

    public void AddToHistory(TelemetryRecord record)
    {
        lock (_historyLock) HistoricalLogs[record.Timestamp] = record;
    }

    public List<TelemetryRecord> GetHistory()
    {
        lock (_historyLock) return HistoricalLogs.Values.Reverse().ToList();
    }

    public void ProcessTelemetry(TelemetryRecord record, int priorityLevel)
    {
        lock (_offlineLock)
        {
            if (OfflineSensors.Contains(record.SensorId)) return;
        }

        if (priorityLevel > 0)
        {
            
            lock (_alertsLock)
            {
                
                if (!ActiveAlerts.Add(record.SensorId)) return;

                CriticalQueue.Enqueue(record, priorityLevel);
            }
        }
        else
        {
            StandardQueue.Enqueue(record);
        }
    }

    public void IssueCommand(ManualCommand command)
    {
        CommandHistory.Push(command);
        if (command.CommandType == "TriggerPump") PumpStates[command.SensorId] = true;
    }

    public ManualCommand? UndoLastCommand()
    {
        if (CommandHistory.Count > 0)
        {
            var command = CommandHistory.Pop();
            command.IsUndone = true;
            if (command.CommandType == "TriggerPump") PumpStates[command.SensorId] = false;
            return command;
        }
        return null;
    }
}