using SimpleSud.Core;

namespace SimpleSud.Application.Ports;

public interface IGameRepository
{
    Task SaveAsync(string sessionId, GameState state, CancellationToken ct = default);
    Task<GameState?> LoadAsync(string sessionId, CancellationToken ct = default);
}
