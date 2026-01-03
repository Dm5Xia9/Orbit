using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Orbit.MediatR;

public static class OrbitOptionsBuilderExtensions
{
    public static OrbitOptionsBuilder UseMediatR(this OrbitOptionsBuilder builder)
    {
        builder.AddPacketExecutor<MediatRPacketExecutor>();
        builder.UseLocalHandlersStorage<LocalHandlersStorage>();
        builder.Services.AddScoped(typeof(IPipelineBehavior<,>), typeof(TopologicPipelineBehavior<,>));

        return builder;
    }
}