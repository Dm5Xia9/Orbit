// Licensed to the Diagramm (ООО "ПЛАНИТ") under one or more agreements.


namespace Orbit.Topology.Mesh;

public class MeshTopologyOptions : TopologyOptions
{
    public MeshNodeType NodeType { get; set; } = MeshNodeType.Cluster;
    public string ConsensusRedisConnectionString { get; set; } = string.Empty;
    public required Uri ExternalUrl { get; set; }
    public Uri? HubUrl { get; set; }
    public required string HubName { get; set; }
    public int TimeoutSeconds { get; set; }
    public int MeshPort { get; set; }
    public string? Tier { get; set; }
}

