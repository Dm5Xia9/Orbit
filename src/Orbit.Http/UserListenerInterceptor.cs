using Microsoft.AspNetCore.Http;
using Orbit.Interceptors;
using Orbit.Transports;

namespace Orbit.Http;

public class UserListenerInterceptor : IOrbitListenerInterceptor
{
    private readonly IHttpContextAccessor _contextAccessor;
    private readonly ClaimsPrincipalJwtConverter _claimsPrincipalJwtConverter;
    
    public UserListenerInterceptor(IHttpContextAccessor contextAccessor, ClaimsPrincipalJwtConverter claimsPrincipalJwtConverter)
    {
        _contextAccessor = contextAccessor;
        _claimsPrincipalJwtConverter = claimsPrincipalJwtConverter;
    }

    public Task Invoke(BaseTransportPacket packet)
    {
        if (!packet.Headers.TryGetValue("Authorization", out string? authorization) ||
            !authorization.StartsWith("Bearer ") || 
            _contextAccessor.HttpContext == null) return Task.CompletedTask;
        
        var jwt = authorization.Substring("Bearer ".Length).Trim();
        var claims = _claimsPrincipalJwtConverter.ValidateJwt(jwt);
        _contextAccessor.HttpContext.User = claims;

        return Task.CompletedTask;
    }
}