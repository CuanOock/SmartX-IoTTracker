using System;
using System.Collections.Generic;
using System.Linq;
using SmartX.Api.Models;

namespace SmartX.Api.Services;

public class PredictiveEngine
{
    public List<PredictiveInsight> GenerateInsights(DeviceStateManager stateManager)
    {
        var insights = new List<PredictiveInsight>();
        insights.AddRange(GetFaultyDevices(stateManager));
        insights.AddRange(GetOfflineSensors(stateManager));
        insights.AddRange(GetPatterns(stateManager));
        insights.AddRange(GetMultiplePumps(stateManager));
        return insights;
    }

    private List<PredictiveInsight> GetFaultyDevices(DeviceStateManager manager)
    {
        var insights = new List<PredictiveInsight>();
        foreach (var kvp in manager.ManualAlertCounts.Where(x => x.Value >= 2))
        {
            var device = manager.LiveDevices.Values.FirstOrDefault(d => d.Id == kvp.Key);
            if (device != null)
            {
                insights.Add(new PredictiveInsight { Title = "Faulty Device Detected", Description = $"Sensor {device.MacAddress} flagged multiple times.", InsightType = "Warning", RelatedSensorId = kvp.Key });
            }
        }
        return insights;
    }

    private List<PredictiveInsight> GetOfflineSensors(DeviceStateManager manager)
    {
        var insights = new List<PredictiveInsight>();
        foreach (var id in manager.GetOfflineSensors())
        {
            var device = manager.LiveDevices.Values.FirstOrDefault(d => d.Id == id);
            if (device != null && (!manager.ManualAlertCounts.ContainsKey(id) || manager.ManualAlertCounts[id] < 2))
            {
                insights.Add(new PredictiveInsight { Title = "Sensor Offline", Description = $"Sensor {device.MacAddress} offline.", InsightType = "Warning", RelatedSensorId = id });
            }
        }
        return insights;
    }

    private List<PredictiveInsight> GetPatterns(DeviceStateManager manager)
    {
        var insights = new List<PredictiveInsight>();
        var frequent = manager.SearchHistory.GroupBy(s => s).Where(g => g.Count() >= 2).OrderByDescending(g => g.Count()).Take(3);
        foreach (var search in frequent)
        {
            insights.Add(new PredictiveInsight { Title = "Frequent Activity Pattern", Description = $"You frequently search for '{search.Key}'.", InsightType = "Pattern" });
        }
        return insights;
    }

    private List<PredictiveInsight> GetMultiplePumps(DeviceStateManager manager)
    {
        var insights = new List<PredictiveInsight>();
        var activeIds = manager.PumpStates.Where(kvp => kvp.Value).Select(kvp => kvp.Key).ToList();
        if (activeIds.Count < 2) return insights;

        var sensors = manager.LiveDevices.Values.Where(d => activeIds.Contains(d.Id));
        var groups = sensors.GroupBy(s => s.DeploymentLocation.Split("->").Last().Trim());

        foreach (var group in groups.Where(g => g.Count() >= 2))
        {
            insights.Add(new PredictiveInsight { Title = "Multiple Pumps Triggered", Description = $"Multiple pumps active in {group.Key}.", InsightType = "Info" });
        }
        return insights;
    }
}