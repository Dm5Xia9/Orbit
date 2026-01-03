using Microsoft.Extensions.DependencyInjection;

namespace Orbit.Redis;

public static class OrbitOptionsBuilderExtensions
{
    public static OrbitOptionsBuilder UseRedisBuffer(this OrbitOptionsBuilder builder)
    {
        builder.UseBuffer<RedisConsensus>();
        return builder;
    }
}