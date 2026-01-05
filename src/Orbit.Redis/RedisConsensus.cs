// Licensed to the Diagramm (ООО "ПЛАНИТ") under one or more agreements.

using System.Text.Json;
using Microsoft.Extensions.Options;
using Orbit.Topology.Mesh;
using StackExchange.Redis;

namespace Orbit.Redis;

internal class RedisConsensus : IGlobalBuffer
{
    private readonly RedisOptions _redisOptions;
    private readonly IConnectionMultiplexer _redis;

    public RedisConsensus(IOptions<RedisOptions> redisOptions)
    {
        _redisOptions = redisOptions.Value;
        _redis = ConnectionMultiplexer.Connect(_redisOptions.ConsensusRedisConnectionString!);
    }

    public void PublishMessage<T>(string channel, T message)
    {
        var subscriber = _redis.GetSubscriber();
        var json = JsonSerializer.Serialize(message);
        subscriber.Publish(RedisChannel.Literal(channel), json);
    }

    public void Subscribe<T>(string channel, Action<T> handler)
    {
        var subscriber = _redis.GetSubscriber();
        subscriber.Subscribe(RedisChannel.Literal(channel), (c, m) =>
        {
            var json = m.Box() as byte[];
            var obj = JsonSerializer.Deserialize<T>(json);
            handler(obj);
        });
    }

    public void Subscribe(string channel, Action handler)
    {
        var subscriber = _redis.GetSubscriber();
        subscriber.Subscribe(RedisChannel.Literal(channel), (c, m) =>
        {
            handler();
        });
    }

    public T? GetValue<T>(string key)
    {
        var json = _redis.GetDatabase()
            .StringGet(new RedisKey(key));
        if (json.IsNull)
        {
            return default;
        }

        return JsonSerializer.Deserialize<T>(json);
    }

    public void SetValue<T>(string key, T value)
    {
        var json = JsonSerializer.Serialize(value);
        _redis.GetDatabase()
            .StringSet(new RedisKey(key), json);
    }
}