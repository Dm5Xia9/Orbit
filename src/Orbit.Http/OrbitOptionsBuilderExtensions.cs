using Microsoft.Extensions.DependencyInjection;

namespace Orbit.Http;

public static class OrbitOptionsBuilderExtensions
{
    public static OrbitOptionsBuilder UseHttpTransport(this OrbitOptionsBuilder builder)
    {
        builder.AddListenerInterceptor<UserListenerInterceptor>();
        builder.AddSenderInterceptor<UserSenderInterceptor>();
        builder.UseTransport<HttpTransportProtocol, HttpTransportSender>();
        builder.Services.AddSingleton<OrbitJsonService>();
        return builder;
    }
}