// Licensed to the Diagramm (ООО "ПЛАНИТ") under one or more agreements.

using System.Collections.Immutable;
using System.Reflection;

namespace Orbit.Topology;
public interface ILocalHandlersStorage
{
    Task<object?> ExecuteRequest(object request, IServiceProvider serviceProvider);
    ImmutableArray<string> GetAllAvailableHandlers();
    IEnumerable<MeshNodeHandlerInfo> GetAllAvailableRequests();
    ImmutableArray<string> GetAllAvailableHandlers(Assembly assembly);
    ImmutableArray<string> GetAllAvailableHandlers(Type[] requests);
    bool HandlerExist<TRequest, TResponse>();
}