using Microsoft.AspNetCore.Builder;

namespace Orbit.MediatR;

public interface IPacketExecutor
{
    public Task<object?> Execute(object packet, IServiceProvider serviceProvider);
}