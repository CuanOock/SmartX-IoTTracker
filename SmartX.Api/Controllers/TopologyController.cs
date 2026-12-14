using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartX.Api.Services;
using SmartX.Api.DataStructures;
using System;
using System.Linq;

namespace SmartX.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TopologyController(DeviceStateManager stateManager, MeshTopologyService meshService) : ControllerBase
{
    [HttpGet("graph")]
    public IActionResult GetGraph()
    {
        var allSensors = stateManager.LiveDevices.Values.ToList();
        meshService.BuildGraph(allSensors);

        var offline = stateManager.GetOfflineSensors().ToHashSet();
        var activeGraph = meshService.GetActiveGraph(offline, allSensors);

        var nodes = allSensors
            .Where(s => !offline.Contains(s.Id))
            .Select(s => new {
                s.MacAddress,
                Facility = string.IsNullOrWhiteSpace(s.DeploymentLocation) ? "Unknown" : s.DeploymentLocation.Split("->").Last().Trim(),
                s.Category
            }).ToList();

        return Ok(new { Graph = activeGraph, Nodes = nodes });
    }

    [HttpGet("route-bfs/{startMac}/{targetMac}")]
    public IActionResult GetRouteBFS(string startMac, string targetMac)
    {
        var allSensors = stateManager.LiveDevices.Values.ToList();
        meshService.BuildGraph(allSensors);
        var offline = stateManager.GetOfflineSensors().ToHashSet();
        var activeGraph = meshService.GetActiveGraph(offline, allSensors);

        var path = meshService.FindShortestPathBFS(activeGraph, startMac, targetMac);
        return Ok(path);
    }

    [HttpGet("dfs/{startMac}")]
    public IActionResult GetDFS(string startMac)
    {
        var allSensors = stateManager.LiveDevices.Values.ToList();
        meshService.BuildGraph(allSensors);
        var offline = stateManager.GetOfflineSensors().ToHashSet();
        var activeGraph = meshService.GetActiveGraph(offline, allSensors);

        var reachableNodes = meshService.GetReachableNodesDFS(activeGraph, startMac);
        return Ok(reachableNodes);
    }

    [HttpGet("mst/{startMac}")]
    public IActionResult GetMST(string startMac)
    {
        var allSensors = stateManager.LiveDevices.Values.ToList();
        meshService.BuildGraph(allSensors);
        var offline = stateManager.GetOfflineSensors().ToHashSet();
        var activeGraph = meshService.GetActiveGraph(offline, allSensors);

        var mst = meshService.PrimMST(activeGraph, startMac);
        return Ok(mst);
    }

    [HttpGet("historical-range")]
    public IActionResult GetHistoricalRange(DateTime start, DateTime end)
    {
        var tree = new CustomTelemetryTree();
        foreach (var record in stateManager.GetHistory())
        {
            tree.Insert(record);
        }
        return Ok(tree.GetRange(start, end));
    }
}