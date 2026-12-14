using System;
using System.Collections.Generic;
using System.Linq;
using SmartX.Api.Models;

namespace SmartX.Api.Services;

public class MeshEdge
{
    public string SourceMac { get; set; } = string.Empty;
    public string DestinationMac { get; set; } = string.Empty;
    public int Weight { get; set; }
}

public class MeshTopologyService
{
    
    public Dictionary<string, List<MeshEdge>> Graph { get; } = new();
    private readonly Random _random = new();

    private List<string> _allRegisteredMacs = new();

    public void BuildGraph(IEnumerable<Sensor> allSensors)
    {
        var currentMacs = allSensors.Select(s => s.MacAddress).OrderBy(x => x).ToList();

        
        if (_allRegisteredMacs.SequenceEqual(currentMacs) && Graph.Count > 0)
        {
            return;
        }

        _allRegisteredMacs = currentMacs;
        Graph.Clear();

        var sensorList = allSensors.ToList();

        foreach (var s in sensorList)
        {
            Graph[s.MacAddress] = new List<MeshEdge>();
        }

        string GetFacility(string location)
        {
            if (string.IsNullOrWhiteSpace(location)) return "Unknown";
            var parts = location.Split(new[] { "->" }, StringSplitOptions.None);
            return parts.Last().Trim();
        }

        var facilityCNodes = sensorList.Where(s => GetFacility(s.DeploymentLocation) == "Facility C").ToList();
        string? bridgeNodeMac = facilityCNodes.FirstOrDefault()?.MacAddress;

        for (int i = 0; i < sensorList.Count; i++)
        {
            for (int j = i + 1; j < sensorList.Count; j++)
            {
                var nodeA = sensorList[i];
                var nodeB = sensorList[j];
                var facA = GetFacility(nodeA.DeploymentLocation);
                var facB = GetFacility(nodeB.DeploymentLocation);

                bool isNodeA_C = facA == "Facility C";
                bool isNodeB_C = facB == "Facility C";

                if (isNodeA_C != isNodeB_C)
                {
                    bool isBridgeConnection = (nodeA.MacAddress == bridgeNodeMac) || (nodeB.MacAddress == bridgeNodeMac);

                    if (!isBridgeConnection) continue;

                    int weight = _random.Next(5, 15);
                    Graph[nodeA.MacAddress].Add(new MeshEdge { SourceMac = nodeA.MacAddress, DestinationMac = nodeB.MacAddress, Weight = weight });
                    Graph[nodeB.MacAddress].Add(new MeshEdge { SourceMac = nodeB.MacAddress, DestinationMac = nodeA.MacAddress, Weight = weight });
                }
                else
                {
                    if (_random.Next(100) > 25)
                    {
                        int weight = _random.Next(1, 20);
                        Graph[nodeA.MacAddress].Add(new MeshEdge { SourceMac = nodeA.MacAddress, DestinationMac = nodeB.MacAddress, Weight = weight });
                        Graph[nodeB.MacAddress].Add(new MeshEdge { SourceMac = nodeB.MacAddress, DestinationMac = nodeA.MacAddress, Weight = weight });
                    }
                }
            }
        }
    }

    
    public Dictionary<string, List<MeshEdge>> GetActiveGraph(HashSet<Guid> offlineSensorIds, IEnumerable<Sensor> allSensors)
    {
        var activeGraph = new Dictionary<string, List<MeshEdge>>();
        var offlineMacs = allSensors.Where(s => offlineSensorIds.Contains(s.Id)).Select(s => s.MacAddress).ToHashSet();

        foreach (var kvp in Graph)
        {
            if (offlineMacs.Contains(kvp.Key)) continue;

            var activeEdges = kvp.Value.Where(e => !offlineMacs.Contains(e.DestinationMac)).ToList();
            activeGraph[kvp.Key] = activeEdges;
        }
        return activeGraph;
    }

    
    public List<string> FindShortestPathBFS(Dictionary<string, List<MeshEdge>> activeGraph, string startMac, string targetMac)
    {
        var visited = new HashSet<string>();
        var queue = new Queue<List<string>>();

        if (!activeGraph.ContainsKey(startMac) || !activeGraph.ContainsKey(targetMac)) return new List<string>();

        queue.Enqueue(new List<string> { startMac });
        visited.Add(startMac);

        while (queue.Count > 0)
        {
            var path = queue.Dequeue();
            var current = path.Last();

            if (current == targetMac) return path;

            foreach (var edge in activeGraph[current])
            {
                if (!visited.Contains(edge.DestinationMac))
                {
                    visited.Add(edge.DestinationMac);
                    var newPath = new List<string>(path) { edge.DestinationMac };
                    queue.Enqueue(newPath);
                }
            }
        }
        return new List<string>();
    }

    public List<string> GetReachableNodesDFS(Dictionary<string, List<MeshEdge>> activeGraph, string startMac)
    {
        var visited = new HashSet<string>();
        if (!activeGraph.ContainsKey(startMac)) return visited.ToList();
        DFSRecursive(activeGraph, startMac, visited);
        return visited.ToList();
    }

    private void DFSRecursive(Dictionary<string, List<MeshEdge>> activeGraph, string current, HashSet<string> visited)
    {
        visited.Add(current);
        foreach (var edge in activeGraph[current])
        {
            if (!visited.Contains(edge.DestinationMac))
            {
                DFSRecursive(activeGraph, edge.DestinationMac, visited);
            }
        }
    }

    public List<MeshEdge> PrimMST(Dictionary<string, List<MeshEdge>> activeGraph, string startMac)
    {
        var mst = new List<MeshEdge>();
        if (!activeGraph.ContainsKey(startMac)) return mst;

        var visited = new HashSet<string> { startMac };
        var priorityQueue = new PriorityQueue<MeshEdge, int>();

        foreach (var edge in activeGraph[startMac])
            priorityQueue.Enqueue(edge, edge.Weight);

        while (priorityQueue.Count > 0)
        {
            var edge = priorityQueue.Dequeue();
            if (visited.Contains(edge.DestinationMac)) continue;

            visited.Add(edge.DestinationMac);
            mst.Add(edge);

            foreach (var nextEdge in activeGraph[edge.DestinationMac])
            {
                if (!visited.Contains(nextEdge.DestinationMac))
                {
                    priorityQueue.Enqueue(nextEdge, nextEdge.Weight);
                }
            }
        }
        return mst;
    }
}