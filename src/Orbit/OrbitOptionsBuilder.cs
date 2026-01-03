using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Orbit.Interceptors;
using Orbit.MediatR;
using Orbit.Redis;
using Orbit.Topology;
using Orbit.Transports;

namespace Orbit;

public class OrbitOptionsBuilder
{
    private readonly OrbitOptions _options = new OrbitOptions();
    private readonly IServiceCollection _services;

    public OrbitOptionsBuilder(IServiceCollection services)
    {
        _services = services;
    }
    
    public IServiceCollection Services => _services;
    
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
        _options.Interceptors.Add(typeof(T));
        return this;
    }
    
    public OrbitOptionsBuilder AddSenderInterceptor<T>()
        where T: IOrbitSenderInterceptor
    {
        _options.Interceptors.Add(typeof(T));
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
    internal List<Type> Interceptors { get; set; } = new List<Type>();
    internal List<Type> PacketExecutors { get; set; } = new List<Type>();
    internal Type? GlobalBuffer { get; set; }
    internal Type? TransportListener { get; set; }
    internal Type? TransportSender { get; set; }
    internal Type? LocalHandlersStorage { get; set; }
    
    internal List<Action<WebApplication>> Middlewares { get; set; } = new List<Action<WebApplication>>();
    public bool IsValid()
    {
        return GlobalBuffer != null || TransportListener != null || TransportSender != null  || LocalHandlersStorage != null;;
    }
}