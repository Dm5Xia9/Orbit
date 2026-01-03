namespace Orbit.Tiers;

public interface ITierContext
{
    string? Tier { get; set; }
}

public class TierContext : ITierContext
{
    public string? Tier { get; set; }
}