// Licensed to the Diagramm (ООО "ПЛАНИТ") under one or more agreements.

using System.Collections.Immutable;
using System.Diagnostics;
using Microsoft.Extensions.Options;

namespace Orbit.Topology.Mesh;

internal class ServiceMeshStorage
{
    private readonly MeshTopologyOptions _meshTopologyOptions;
    private readonly object _lock = new();
    public ServiceMeshStorage(IOptions<MeshTopologyOptions> meshTopologyOptions)
    {
        _meshTopologyOptions = meshTopologyOptions.Value;
    }

    public void Reset(ServiceMesh serviceMesh)
    {
        lock (_lock)
        {
            Mesh = serviceMesh;
        }
    }

    public void RemoveNodes(List<MeshNode> nodes)
    {
        lock (_lock)
        {
            Mesh.Nodes = Mesh.Nodes.RemoveAll(nodes.Contains);
        }
    }

    public void UpsertNode(MeshNode node)
    {
        lock (_lock)
        {
            var exNode = Mesh.Nodes.FirstOrDefault(p => p.Uri == node.Uri);
            if (exNode != null)
            {
                exNode.Handlers = node.Handlers;
            }
            else
            {
                Mesh.Nodes = Mesh.Nodes.Add(node);
            }
        }
    }

    public ServiceMesh? Mesh { get; private set; } = new ServiceMesh();

    public async Task<List<MeshNode>> CheckNodesAsync(int secondTimeout, int retryCount = 3)
    {
        using var httpClient = new HttpClient();
        httpClient.Timeout = TimeSpan.FromSeconds(secondTimeout);
        var unavailableNodes = new List<MeshNode>();

        foreach (var node in Mesh.Nodes.Where(p => p.NodeType == MeshNodeType.Cluster).ToArray())
        {
            var isAvailable = false;

            for (var i = 0; i < retryCount; i++)
            {
                try
                {
                    var response = await httpClient.GetAsync(node.Uri);
                    isAvailable = true;
                    break;
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    // Игнорируем ошибки, просто пробуем снова
                }
            }

            if (!isAvailable)
            {
                unavailableNodes.Add(node);
            }
        }

        return new List<MeshNode>();
        // return unavailableNodes;
    }
}

