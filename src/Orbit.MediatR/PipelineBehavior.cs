using MediatR;
using Orbit.Topology;

namespace Orbit.MediatR;


public class TopologicPipelineBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly ITopologyProtocol _topologyProtocol;
    private readonly ILocalHandlersStorage _localHandlersStorage;

    public TopologicPipelineBehavior(ITopologyProtocol topologyProtocol, ILocalHandlersStorage localHandlersStorage)
    {
        _topologyProtocol = topologyProtocol;
        _localHandlersStorage = localHandlersStorage;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (_localHandlersStorage.HandlerExist<TRequest, TResponse>())
        {
            return await next();
        }

        var result = await _topologyProtocol.SendPacketAsync<TRequest, TResponse>(request);
        if (result.IsError)
        {
            throw new TopologicException(result.ErrorMessage);
        }

        return result.ResponseValue;
    }
}