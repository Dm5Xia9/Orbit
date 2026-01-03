namespace Orbit.Topology;

public class TopologyProtocolResponse<TResponseValue>
{
    public readonly TResponseValue? ResponseValue;
    public readonly bool IsError;
    public readonly string ErrorMessage;

    public TopologyProtocolResponse(TResponseValue responseValue)
    {
        ResponseValue = responseValue;
        IsError = false;
        ErrorMessage = string.Empty;
    }
    
    public TopologyProtocolResponse(string errorMessage)
    {
        IsError = true;
        ErrorMessage = errorMessage;
    }

    
}