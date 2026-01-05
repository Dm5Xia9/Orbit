using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Orbit.Interceptors;
using Orbit.MediatR;
using Orbit.Tiers;
using Orbit.Topology;
using Orbit.Topology.Mesh;
using Orbit.Transports;

namespace Orbit;

public static class OrbitServiceCollectionExtensions
{
    public static IServiceCollection AddOrbit(this IServiceCollection services, Action<OrbitOptionsBuilder> configure)
    {
        var builder = new OrbitOptionsBuilder(services);
        configure.Invoke(builder);
        
        var options = builder.Build();
        
        foreach (var optionsInterceptor in options.TransportInterceptors)
        {
            services.AddScoped(typeof(IOrbitListenerInterceptor),optionsInterceptor); 
        }
        
        foreach (var optionsInterceptor in options.SenderInterceptors)
        {
            services.AddScoped(typeof(IOrbitSenderInterceptor),optionsInterceptor); 
        }
        
        foreach (var packetExecutor in options.PacketExecutors)
        {
            services.AddScoped(typeof(IPacketExecutor), packetExecutor); 
        }

        services.AddHttpContextAccessor();
        
        services.AddSingleton(options);
        services.Configure<MeshTopologyOptions>(options.MeshTopologyConfiguration!);
        services.AddSingleton(typeof(ILocalHandlersStorage),options.LocalHandlersStorage!);
        services.AddSingleton(typeof(IGlobalBuffer),options.GlobalBuffer!);
        services.AddSingleton<ServiceMeshStorage>();
        services.AddHostedService<MeshProcess>();
        services.AddScoped<ITopologyProtocol, MeshTopologyProtocol>();
        services.AddSingleton(typeof(ITransportListener), options.TransportListener!);
        services.AddScoped(typeof(ITransportSender), options.TransportSender!);
        services.AddScoped<ITierContext, TierContext>();
        services.AddHealthChecks()
            .AddCheck<MeshProcessHealthCheck>("mesh");
        return services;
    }

    public static IEndpointRouteBuilder UseOrbit(this WebApplication app)
    {
        var options = app.Services.GetRequiredService<IOptions<MeshTopologyOptions>>();
        var orbitOptions = app.Services.GetRequiredService<OrbitOptions>();

        WebApplicationBuilder meshAppBuilder = orbitOptions.TransportWebApplication!;
        meshAppBuilder.Services.AddHealthChecks()
            .AddCheck<MeshProcessHealthCheck>("mesh");

        var meshApp = meshAppBuilder.Build();
        meshApp.Urls.Add($"http://*:{options.Value.MeshPort}");

        var transport = app.Services.GetRequiredService<ITransportListener>();
        transport.Listen(meshApp, app.Services);
        meshApp.MapHealthChecks("/healthz");
        meshApp.RunAsync();

        app.MapHealthChecks("/healthz");

        foreach (var orbitOptionsMiddleware in orbitOptions.Middlewares)
        {
            orbitOptionsMiddleware(app);
        }
        
        return app;
    }
}