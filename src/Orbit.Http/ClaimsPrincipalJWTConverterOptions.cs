namespace Orbit.Http;

public class ClaimsPrincipalJwtConverterOptions
{
    public string Issuer { get; set; }
    public string Audience { get; set; }
    public string SecretKey { get; set; }
    public int ExpiresMinutes { get; set; }
}