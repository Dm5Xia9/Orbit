using System.Reflection;

namespace Orbit.MediatR;

public class MediatROptions
{
    public Assembly[] Assemblies { get; set; } = Array.Empty<Assembly>();
}