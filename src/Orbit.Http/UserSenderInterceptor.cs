using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;
using Orbit.Interceptors;
using Orbit.Transports;

namespace Orbit.Http;

public class UserSenderInterceptor : IOrbitSenderInterceptor
{
    private readonly IHttpContextAccessor _contextAccessor;
    private readonly ClaimsPrincipalJwtConverter _claimsPrincipalJwtConverter;
    
    public UserSenderInterceptor(IHttpContextAccessor contextAccessor, ClaimsPrincipalJwtConverter claimsPrincipalJwtConverter)
    {
        _contextAccessor = contextAccessor;
        _claimsPrincipalJwtConverter = claimsPrincipalJwtConverter;
    }
    
    public Task Invoke<TValue>(TransportPacket<TValue> packet)
    {
        if (_contextAccessor.HttpContext is { User.Identity.IsAuthenticated: true })
        {
            var user = _contextAccessor.HttpContext.User;
            var jwt = _claimsPrincipalJwtConverter.Convert(user);
            packet.Headers["Authorization"] = $"Bearer {jwt}";
        }
        
        return Task.CompletedTask;
    }
}