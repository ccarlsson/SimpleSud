namespace SimpleSud.Application.Ports;

public interface IRng
{
    double NextDouble();
    int Next(int minInclusive, int maxExclusive);
}
