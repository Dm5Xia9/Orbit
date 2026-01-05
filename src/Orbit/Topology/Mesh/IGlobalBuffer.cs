namespace Orbit.Topology.Mesh;

public interface IGlobalBuffer
{
    public void PublishMessage<T>(string channel, T message);
    public void Subscribe<T>(string channel, Action<T> handler);
    public void Subscribe(string channel, Action handler);
    public T? GetValue<T>(string key);
    public void SetValue<T>(string key, T value);
}