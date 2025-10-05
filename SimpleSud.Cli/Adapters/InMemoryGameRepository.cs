using System.Collections.Concurrent;
using SimpleSud.Application;
using SimpleSud.Application.Ports;

namespace SimpleSud.Cli.Adapters;

internal class InMemoryGameRepository : IGameRepository
{
    private readonly ConcurrentDictionary<string, GameState> _store = new();

    public Task SaveAsync(string sessionId, GameState state, CancellationToken ct = default)
    {
        _store[sessionId] = state;
        return Task.CompletedTask;
    }

    public Task<GameState?> LoadAsync(string sessionId, CancellationToken ct = default)
    {
        _store.TryGetValue(sessionId, out var state);
        return Task.FromResult(state);
    }
}
