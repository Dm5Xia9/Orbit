using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Orbit.Http;

public class ClaimsPrincipalJwtConverter
{
    private readonly IOptions<ClaimsPrincipalJwtConverterOptions> _options;
    private readonly SigningCredentials  _signingCredentials;
    private readonly SymmetricSecurityKey _signingKey;
    
    public ClaimsPrincipalJwtConverter(IOptions<ClaimsPrincipalJwtConverterOptions> options)
    {
        _options = options;
        _signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Value.SecretKey));
        _signingCredentials = new SigningCredentials(
            _signingKey,
            SecurityAlgorithms.HmacSha256);
    }
    
    public string Convert(ClaimsPrincipal principal)
    {
        var token = new JwtSecurityToken(
            issuer: _options.Value.Issuer,
            audience: _options.Value.Audience,
            claims: principal.Claims,
            expires: DateTime.UtcNow.AddMinutes(_options.Value.ExpiresMinutes),
            signingCredentials: _signingCredentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    
    public ClaimsPrincipal ValidateJwt(string jwt)
    {
        var handler = new JwtSecurityTokenHandler();

        var parameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = _options.Value.Issuer,

            ValidateAudience = true,
            ValidAudience = _options.Value.Audience,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = _signingKey,

            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1)
        };

        return handler.ValidateToken(jwt, parameters, out _);
    }

}