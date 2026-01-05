using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;

namespace Orbit.Http;

public static class OrbitOptionsBuilderExtensions
{
    public static OrbitOptionsBuilder UseHttpTransport(this OrbitOptionsBuilder builder, Action<HttpTransportBuilder>? configuration = null)
    {
        var b = new HttpTransportBuilder(builder);
        configuration?.Invoke(b);
        return builder;
    }
}

public class HttpTransportBuilder
{
    private readonly OrbitOptionsBuilder _internalBuilder;

    public HttpTransportBuilder(OrbitOptionsBuilder internalBuilder)
    {
        _internalBuilder = internalBuilder;
        _internalBuilder.AddListenerInterceptor<UserListenerInterceptor>();
        _internalBuilder.AddSenderInterceptor<UserSenderInterceptor>();
        _internalBuilder.UseTransport<HttpTransportProtocol, HttpTransportSender>();
        _internalBuilder.Services.AddSingleton<OrbitJsonService>();
        _internalBuilder.Services.AddSingleton<ClaimsPrincipalJwtConverter>();
        _internalBuilder.Services.Configure<ClaimsPrincipalJwtConverterOptions>(p =>
        {
            p.SecretKey = "no-secret-key";
            p.Audience = "no-audience";
            p.ExpiresMinutes = 30;
            p.Issuer = "no-issuer";
        });
        _internalBuilder.TransportServices.AddSingleton<OrbitJsonService>();
    }
    
    public HttpTransportBuilder UseConfiguration(IConfiguration configuration)
    {
        _internalBuilder.Services.Configure<ClaimsPrincipalJwtConverterOptions>(configuration);
        return this;
    }
}