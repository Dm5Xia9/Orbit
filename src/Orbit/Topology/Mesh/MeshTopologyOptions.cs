// Licensed to the Diagramm (ООО "ПЛАНИТ") under one or more agreements.


namespace Orbit.Topology.Mesh;

public class MeshTopologyOptions
{
    public MeshNodeType NodeType { get; set; } = MeshNodeType.Cluster;
    public required string ExternalUrl { get; set; }
    public string? HubUrl { get; set; } 
    public required string HubName { get; set; }
    public int TimeoutSeconds { get; set; }
    public int MeshPort { get; set; }
    public string? Tier { get; set; }
}

