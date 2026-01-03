namespace Orbit.Transports;

public class TransportPacket<TRequest> : BaseTransportPacket
{
    public TransportPacket(TRequest request)
    {
        Request = request;
        Headers = new();
        RequestObject = request;
    }
    
    public TRequest Request { get; init; }
}

public abstract class BaseTransportPacket
{
    public object RequestObject { get; init; }
    public Dictionary<string, string> Headers { get; init; }
}