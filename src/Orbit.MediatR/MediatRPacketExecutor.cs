using MediatR;
using Orbit.Topology;

namespace Orbit.MediatR;

public class MediatRPacketExecutor : IPacketExecutor
{
    private readonly ILocalHandlersStorage  _localHandlersStorage;

    public MediatRPacketExecutor(ILocalHandlersStorage localHandlersStorage)
    {
        _localHandlersStorage = localHandlersStorage;
    }
    
    public async Task<object?> Execute(object packet, IServiceProvider serviceProvider)
    {
        if (packet is IBaseRequest request)
        {
            return await _localHandlersStorage.ExecuteRequest(packet, serviceProvider);
        }
        
        return null;
    }
}