using SimpleMediator;
using SimpleSud.Application.Views;
using SimpleSud.Core;

namespace SimpleSud.Application.Requests.Commands;

public sealed record MoveCommand(string SessionId, string DirectionToken) : IRequest<(GameMessage[] messages, RoomView room)>;

public sealed class MoveHandler : IRequestHandler<MoveCommand, (GameMessage[] messages, RoomView room)>
{
    private readonly GameFacade _game;
    private readonly Ports.IGameRepository _repo;

    public MoveHandler(GameFacade game, Ports.IGameRepository repo)
    {
        _game = game;
        _repo = repo;
    }

    public async Task<(GameMessage[] messages, RoomView room)> Handle(MoveCommand request, CancellationToken cancellationToken)
    {
        var state = await _repo.LoadAsync(request.SessionId, cancellationToken)
                    ?? throw new InvalidOperationException("Session not found");

        if (!TryParseDirection(request.DirectionToken, out var dir))
        {
            var warn = new GameMessage("Okänd riktning.", "warn");
            return ([warn], _game.GetRoomView(state));
        }

        var result = _game.Move(state, dir);
        await _repo.SaveAsync(request.SessionId, state, cancellationToken);
        return result;
    }

    private static bool TryParseDirection(string token, out Direction dir)
    {
        dir = default;
        if (string.IsNullOrWhiteSpace(token)) return false;
        var t = token.Trim().ToLowerInvariant();
        switch (t)
        {
            case "n":
            case "north":
                dir = Direction.North; return true;
            case "e":
            case "east":
                dir = Direction.East; return true;
            case "s":
            case "south":
                dir = Direction.South; return true;
            case "w":
            case "west":
                dir = Direction.West; return true;
            case "u":
            case "up":
                dir = Direction.Up; return true;
            case "d":
            case "down":
                dir = Direction.Down; return true;
            default:
                return false;
        }
    }
}
