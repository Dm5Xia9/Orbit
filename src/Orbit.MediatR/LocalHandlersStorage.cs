// Licensed to the Diagramm (ООО "ПЛАНИТ") under one or more agreements.

using System.Collections.Immutable;
using System.Reflection;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Orbit.Topology;
using Orbit.Topology.Mesh;

namespace Orbit.MediatR;

public class LocalHandlersStorage : ILocalHandlersStorage
{
    private readonly MeshTopologyOptions _meshTopologyOptions;
    private readonly List<MeshNodeHandlerInfo> _meshNodeHandlers;
    private readonly HashSet<Type> _existHandlers;
    public LocalHandlersStorage(MeshTopologyOptions meshTopologyOptions)
    {
        _meshTopologyOptions = meshTopologyOptions;

        _existHandlers = meshTopologyOptions
                  .Assemblies.SelectMany(p => p.GetTypes()
                  .Where(t => t.IsClass && !t.IsAbstract &&
                              t.GetInterfaces().Any(i => i.IsGenericType &&
                              i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>)))
                  .ToList())
                  .ToHashSet();

        var handlers = GetAllAvailableHandlers()
            .ToHashSet();
        _meshNodeHandlers = _meshTopologyOptions
            .Assemblies.SelectMany(p => p
               .GetTypes()
               .Select(p => new { Type = p, Attribute = (p.GetCustomAttribute(typeof(DistributedRequestAttribute), false) as DistributedRequestAttribute)! })
            .Where(t => t.Attribute != null)
               .Where(p => handlers.Contains(p.Type.AssemblyQualifiedName!))
               .Select(p => new MeshNodeHandlerInfo(p.Type.AssemblyQualifiedName!, p.Attribute.Priority))
           ).ToList();
    }

    public Task<object?> ExecuteRequest(object request, IServiceProvider serviceProvider)
    {
        var mediator = serviceProvider.GetRequiredService<IMediator>();
        return mediator.Send(request);
    }
    
    public bool HandlerExist<TRequest, TResponse>()
    {
        var handlerType = typeof(IRequestHandler<>)
            .MakeGenericType(typeof(TRequest), typeof(TResponse));
        
        return _existHandlers.Any(handlerType.IsAssignableFrom);
    }

    public ImmutableArray<string> GetAllAvailableHandlers(Assembly assembly)
    {
        var typesWithIntegrationPermission = assembly
           .GetTypes()
           .Where(t => t.GetCustomAttributes(typeof(DistributedRequestAttribute), false).Length != 0)
           .ToArray();

        return GetAllAvailableHandlers(typesWithIntegrationPermission);
    }

    public IEnumerable<MeshNodeHandlerInfo> GetAllAvailableRequests()
    {
        return _meshNodeHandlers;
    }

    public ImmutableArray<string> GetAllAvailableHandlers()
    {
        return _meshTopologyOptions.Assemblies
            .SelectMany(p => GetAllAvailableHandlers(p))
            .ToImmutableArray();
    }

    public ImmutableArray<string> GetAllAvailableHandlers(Type[] requests)
    {
        List<string> methods = [];

        foreach (var requestType in requests)
        {
            var streamRequestInterface = requestType.GetInterfaces()
                .FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IStreamRequest<>));

            if (streamRequestInterface != null)
            {
                throw new NotImplementedException();
            }

            var requestInterface = requestType.GetInterfaces()
                .FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequest<>));

            if (requestInterface != null)
            {
                var responseType = requestInterface.GenericTypeArguments[0];

                var handlerExists = InvokeGenericMethod(
                    nameof(HandlerExist),
                    requestType, responseType);

                if (handlerExists)
                {
                    methods.Add(requestType.AssemblyQualifiedName!);
                }
            }
        }

        return methods.ToImmutableArray();
    }

    private bool InvokeGenericMethod(string methodName, Type requestType, Type responseType)
    {
        var method = GetType().GetMethod(methodName, BindingFlags.Public | BindingFlags.Instance);

        var genericMethod = method!.MakeGenericMethod(requestType, responseType);

        return (bool)genericMethod.Invoke(this, null)!;
    }
}
