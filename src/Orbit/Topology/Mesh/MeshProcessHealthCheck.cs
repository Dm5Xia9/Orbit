// Licensed to the Diagramm (ООО "ПЛАНИТ") under one or more agreements.

using Microsoft.Extensions.Diagnostics.HealthChecks;
using Orbit.Topology.Mesh;

namespace Orbit.Topology.Mesh;

public class MeshProcessHealthCheck : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        if (MeshProcess.Stated)
        {
            return Task.FromResult(HealthCheckResult.Healthy());
        }

        return Task.FromResult(HealthCheckResult.Unhealthy());
    }
}

