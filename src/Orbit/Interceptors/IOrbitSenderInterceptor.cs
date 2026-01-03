using Orbit.Transports;

namespace Orbit.Interceptors;

public interface IOrbitSenderInterceptor
{
    public Task Invoke<TValue>(TransportPacket<TValue> packet);
}