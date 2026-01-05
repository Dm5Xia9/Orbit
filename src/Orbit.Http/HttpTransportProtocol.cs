// Licensed to the Diagramm (ООО "ПЛАНИТ") under one or more agreements.

using System.Text;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Orbit.Interceptors;
using Orbit.MediatR;
using Orbit.Tiers;
using Orbit.Topology;
using Orbit.Transports;

namespace Orbit.Http;

public class HttpTransportProtocol : ITransportListener
{
   private readonly OrbitJsonService _orbitJsonService;

   public HttpTransportProtocol(OrbitJsonService orbitJsonService)
   {
       _orbitJsonService = orbitJsonService;
   }
   
    public void Listen(WebApplication app, IServiceProvider originalServiceProvider)
    {
        app.MapPost("/gate", async (HttpContext ctx, [FromServices] OrbitJsonService json) =>
        {
            using var reader = new StreamReader(ctx.Request.Body);
            var body = await reader.ReadToEndAsync();

            var packet = json.DeserializeObject<HttpInputPacket>(body);
            
            using var scope = originalServiceProvider.CreateScope();

            var tierContext = scope.ServiceProvider.GetService<ITierContext>();
            if (tierContext != null)
            {
                tierContext.Tier = packet.Tier;
            } 

            var executors = scope.ServiceProvider.GetService<IEnumerable<IPacketExecutor>>();
            var interceptors = scope.ServiceProvider.GetService<IEnumerable<IOrbitListenerInterceptor>>();

            var resultType = Type.GetType(packet!.Type)!;
            var inputRequest = _orbitJsonService.DeserializeObject(packet.Data, resultType);

            var crossPacket = (BaseTransportPacket)(typeof(TransportPacket<>)
                .MakeGenericType(resultType)
                .GetConstructors()[0].Invoke([inputRequest]));
            
            foreach (var orbitListenerInterceptor in interceptors)
            {
                await orbitListenerInterceptor.Invoke(crossPacket);
            }
            
            foreach (var packetExecutor in executors)
            {
                var result = await packetExecutor.Execute(inputRequest, scope.ServiceProvider);
                if (result != null)
                {
                    var resultJson = _orbitJsonService.SerializeObject(result);
                    await ctx.Response.WriteAsync(resultJson);
                    return;
                }
            }

            throw new NotImplementedException();
        });
    }
}

public class HttpTransportSender : ITransportSender
{
    private readonly ITierContext _tierContext;
    private readonly OrbitJsonService _orbitJsonService;

    public HttpTransportSender(ITierContext tierContext, OrbitJsonService orbitJsonService)
    {
        _tierContext = tierContext;
        _orbitJsonService = orbitJsonService;
    }

    public async Task<TopologyProtocolResponse<TResponse>> SendAsync<TRequest, TResponse>(Uri url, TransportPacket<TRequest> request)
    {
        using var httpClient = new HttpClient();
        httpClient.BaseAddress = url;

        var packet = CreatePacket(request);

        var packetJson = _orbitJsonService.SerializeObject(packet);
    
        var resultPacketResponse = await httpClient.PostAsync("/gate", new StringContent(packetJson, Encoding.UTF8, "application/json"));
        if (resultPacketResponse.IsSuccessStatusCode == false)
        {
            return new TopologyProtocolResponse<TResponse>(
                resultPacketResponse.StatusCode.ToString());
        }

        var resultPacketRow = await resultPacketResponse.Content.ReadAsStringAsync();
        var resultPacket = _orbitJsonService.DeserializeObject<TResponse>(resultPacketRow);

        return new TopologyProtocolResponse<TResponse>(resultPacket);
    }

    internal HttpInputPacket CreatePacket<TValue>(TransportPacket<TValue> request)
    {
        var packet = new HttpInputPacket
        {
            Tier = _tierContext.Tier,
            Headers = request.Headers,
            Data = _orbitJsonService.SerializeObject(request.RequestObject),
            Type = request.RequestObject.GetType().AssemblyQualifiedName ?? throw new InvalidOperationException(),
        };
        return packet;
    }

}

public class HttpInputPacket
{
    public string? Tier { get; set; }
    public required string Type { get; set; }
    public required string Data { get; set; }
    public Dictionary<string, string> Headers { get; set; } = new Dictionary<string, string>();
}
