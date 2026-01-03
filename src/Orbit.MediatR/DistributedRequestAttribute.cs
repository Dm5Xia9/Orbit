// Licensed to the Diagramm (ООО "ПЛАНИТ") under one or more agreements.

namespace Orbit.MediatR;

[AttributeUsage(AttributeTargets.Class)]
public class DistributedRequestAttribute : Attribute
{
    public DistributedRequestAttribute(string cluster, int priority = 0)
    {
        Priority = priority;
        Cluster = cluster;
    }

    public int Priority { get; set; }
    public string Cluster { get; set; }
}
