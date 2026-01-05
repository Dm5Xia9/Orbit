// Licensed to the Diagramm (ООО "ПЛАНИТ") under one or more agreements.

using System.Collections.Immutable;
using System.Diagnostics;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Orbit.Interceptors;
using Orbit.Tiers;
using Orbit.Transports;

namespace Orbit.Topology.Mesh;

internal class MeshTopologyProtocol : ITopologyProtocol
{
    private readonly ServiceMeshStorage _serviceMeshStorage;
    private readonly ITransportSender _transportProtocol;
    private readonly IEnumerable<IOrbitSenderInterceptor> _interceptors;
    private readonly MeshTopologyOptions _meshTopologyOptions;
    private readonly ITierContext _tierContext;

    public MeshTopologyProtocol(
        ServiceMeshStorage serviceMeshStorage,
        ITransportSender transportProtocol,
        IEnumerable<IOrbitSenderInterceptor> interceptors,
        IOptions<MeshTopologyOptions> meshTopologyOptions,
        ITierContext tierContext)
    {
        _serviceMeshStorage = serviceMeshStorage;
        _transportProtocol = transportProtocol;
        _interceptors = interceptors;
        _meshTopologyOptions = meshTopologyOptions.Value;
        _tierContext = tierContext;
    }

    public async Task<TopologyProtocolResponse<TResponse>> SendPacketAsync<TRequest, TResponse>(TRequest request)
    {
        var name = request!.GetType().AssemblyQualifiedName!;
        var originTier = _tierContext.Tier ?? _meshTopologyOptions.Tier;

        var candidates = _serviceMeshStorage.Mesh!.Nodes
            .SelectMany(node => node.Handlers.Select(handler => new MeshHandlerCandidate(node, handler)))
            .Where(candidate => candidate.Handler.Id == name);

        var tierMatched = originTier != null
            ? candidates.Where(candidate => string.Equals(candidate.Node.Tier, originTier, StringComparison.OrdinalIgnoreCase))
            : Enumerable.Empty<MeshHandlerCandidate>();

        var node = tierMatched.Any()
            ? tierMatched.MaxBy(candidate => candidate.Handler.Priority)!.Node
            : candidates
                .Where(candidate => string.IsNullOrEmpty(candidate.Node.Tier))
                .MaxBy(candidate => candidate.Handler.Priority)?
                .Node;

        if (node == null)
        {
            return new TopologyProtocolResponse<TResponse>("Операция не доступна");
        }

        var packet = new TransportPacket<TRequest>(request);
        foreach (var orbitSenderInterceptor in _interceptors)
        {
            await orbitSenderInterceptor.Invoke<TRequest>(packet);
        }
        
        return await _transportProtocol.SendAsync<TRequest, TResponse>(new Uri(node.Uri), packet);
    }
}

internal class ServiceMesh
{
    public ImmutableList<MeshNode> Nodes { get; set; } = [];
}

internal record MeshNode(string Uri, MeshNodeType NodeType)
{
    public HashSet<MeshNodeHandlerInfo> Handlers { get; set; } = [];
    public string? Tier { get; init; }
}

internal record MeshNodeConsumer(string Id);
internal record MeshHandlerCandidate(MeshNode Node, MeshNodeHandlerInfo Handler);

