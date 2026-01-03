// Licensed to the Diagramm (ООО "ПЛАНИТ") under one or more agreements.

using System.Reflection;

namespace Orbit.Topology;
public abstract class TopologyOptions
{
    public Assembly[] Assemblies { get; set; } = [];
}
