using SimpleSud.Application.Ports;

namespace SimpleSud.Cli.Adapters;

internal class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}
