using SimpleSud.Core;

namespace SimpleSud.Application;

public class GameState
{
    public required string SessionId { get; init; }
    public required Map Map { get; init; }
    public required PlayerState PlayerState { get; init; }
}
