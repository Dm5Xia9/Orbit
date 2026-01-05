using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Orbit.Redis;

public static class OrbitOptionsBuilderExtensions
{
    public static OrbitOptionsBuilder UseRedisBuffer(this OrbitOptionsBuilder builder, IConfiguration configuration)
    {
        builder.UseBuffer<RedisConsensus>();
        builder.Services.Configure<RedisOptions>(configuration);
        return builder;
    }
}