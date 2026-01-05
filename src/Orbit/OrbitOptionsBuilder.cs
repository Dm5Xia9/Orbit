using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Orbit.Interceptors;
using Orbit.MediatR;
using Orbit.Topology;
using Orbit.Topology.Mesh;
using Orbit.Transports;

namespace Orbit;

public class OrbitOptionsBuilder
{
    private readonly OrbitOptions _options = new OrbitOptions();
    private readonly IServiceCollection _services;
    private readonly IServiceCollection _transportServices;
    private readonly WebApplicationBuilder _transportWebApplication;
    public OrbitOptionsBuilder(IServiceCollection services)
    {
        _services = services;
        _transportWebApplication = WebApplication.CreateSlimBuilder();
        _transportServices = _transportWebApplication.Services;
        _options.TransportWebApplication = _transportWebApplication;
    }
    
    public IServiceCollection Services => _services;
    public IServiceCollection TransportServices => _transportServices;

    public OrbitOptionsBuilder UseMeshConfiguration(IConfiguration configuration)
    {
        _options.MeshTopologyConfiguration = configuration;
        return this;
    }
    
    public OrbitOptionsBuilder UseLocalHandlersStorage<T>()
        where T: ILocalHandlersStorage
    {
        _options.LocalHandlersStorage = typeof(T);
        return this;
    }
    
    public OrbitOptionsBuilder UseBuffer<T>()
        where T: IGlobalBuffer
    {
        _options.GlobalBuffer = typeof(T);
        return this;
    }
    
    public OrbitOptionsBuilder UseTransport<TListener, TSender>()
        where TListener: ITransportListener
        where TSender: ITransportSender
    {
        _options.TransportListener = typeof(TListener);
        _options.TransportSender = typeof(TSender);
        return this;
    }
    
    public OrbitOptionsBuilder AddListenerInterceptor<T>()
        where T: IOrbitListenerInterceptor
    {
        _options.TransportInterceptors.Add(typeof(T));
        return this;
    }
    
    public OrbitOptionsBuilder AddSenderInterceptor<T>()
        where T: IOrbitSenderInterceptor
    {
        _options.SenderInterceptors.Add(typeof(T));
        return this;
    }
    
    public OrbitOptionsBuilder AddPacketExecutor<T>()
        where T: IPacketExecutor
    {
        _options.PacketExecutors.Add(typeof(T));
        return this;
    }
    
    public OrbitOptionsBuilder AddMiddleware(Action<WebApplication> middleware)
    {
        _options.Middlewares.Add(middleware);
        return this;
    }
    public OrbitOptions Build()
    {
        if (_options.IsValid())
        {
            return _options;
        }
        
        throw new Exception("Invalid OrbitOptions");
    }
}

public class OrbitOptions
{
    internal List<Type> SenderInterceptors { get; set; } = new List<Type>();
    internal List<Type> TransportInterceptors { get; set; } = new List<Type>();

    internal List<Type> PacketExecutors { get; set; } = new List<Type>();
    internal Type? GlobalBuffer { get; set; }
    internal Type? TransportListener { get; set; }
    internal Type? TransportSender { get; set; }
    internal Type? LocalHandlersStorage { get; set; }
    internal IConfiguration? MeshTopologyConfiguration { get; set; }
    internal WebApplicationBuilder? TransportWebApplication { get; set; }
    internal List<Action<WebApplication>> Middlewares { get; set; } = new List<Action<WebApplication>>();
    public bool IsValid()
    {
        return GlobalBuffer != null || TransportListener != null || TransportSender != null  || LocalHandlersStorage != null || MeshTopologyConfiguration != null || TransportWebApplication != null;
    }
}