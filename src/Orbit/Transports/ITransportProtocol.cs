// Licensed to the Diagramm (ООО "ПЛАНИТ") under one or more agreements.

using Microsoft.AspNetCore.Builder;
using Orbit.Topology;

namespace Orbit.Transports;

public interface ITransportListener
{
    void Listen(WebApplication app, IServiceProvider originalServiceProvider);
}

public interface ITransportSender
{
    Task<TopologyProtocolResponse<TResponse>> SendAsync<TRequest, TResponse>(Uri url, TransportPacket<TRequest> request);
}