// Licensed to the Diagramm (ООО "ПЛАНИТ") under one or more agreements.

namespace Orbit.Topology;

public interface ITopologyProtocol
{
    Task<TopologyProtocolResponse<TResponse>> SendPacketAsync<TRequest, TResponse>(TRequest request);
}