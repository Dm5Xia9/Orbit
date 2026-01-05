using System.Reflection;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Orbit.MediatR;

public static class OrbitOptionsBuilderExtensions
{
    public static OrbitOptionsBuilder UseMediatR(this OrbitOptionsBuilder builder, params Assembly[] assemblies)
    {
        builder.AddPacketExecutor<MediatRPacketExecutor>();
        builder.UseLocalHandlersStorage<LocalHandlersStorage>();
        builder.Services.AddScoped(typeof(IPipelineBehavior<,>), typeof(TopologicPipelineBehavior<,>));
        builder.Services.AddSingleton(new MediatROptions()
        {
            Assemblies = assemblies,
        });
        
        return builder;
    }
}