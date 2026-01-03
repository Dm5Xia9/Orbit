using Orbit.Transports;

namespace Orbit.Interceptors;

public interface IOrbitListenerInterceptor
{
    public Task Invoke(BaseTransportPacket packet);
}