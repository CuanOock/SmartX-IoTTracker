using System.Collections.Generic;

namespace SmartX.Dashboard.Models;

public class MeshEdgeDto
{
    public string SourceMac { get; set; } = string.Empty;
    public string DestinationMac { get; set; } = string.Empty;
    public int Weight { get; set; }
}

public class MeshNodeDto
{
    public string MacAddress { get; set; } = string.Empty;
    public string Facility { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
}

public class MeshGraphResponse
{
    public Dictionary<string, List<MeshEdgeDto>> Graph { get; set; } = new();
    public List<MeshNodeDto> Nodes { get; set; } = new();
}