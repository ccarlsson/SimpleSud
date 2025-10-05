using SimpleSud.Application.Ports;

namespace SimpleSud.Cli.Adapters;

internal class SystemRng : IRng
{
    private readonly Random _rnd = new();
    public double NextDouble() => _rnd.NextDouble();
    public int Next(int minInclusive, int maxExclusive) => _rnd.Next(minInclusive, maxExclusive);
}
