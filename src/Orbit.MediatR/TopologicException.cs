namespace Orbit.MediatR;

public class TopologicException : Exception
{
    public string Error { get; set; }
    public TopologicException(string error) : base(error)
    {
        Error = error;
    }
}