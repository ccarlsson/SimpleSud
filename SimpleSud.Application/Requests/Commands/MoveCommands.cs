using SimpleMediator;
using SimpleSud.Application.Views;
using SimpleSud.Core;

namespace SimpleSud.Application.Requests.Commands;

public sealed record MoveCommand(string SessionId, Direction Direction) : IRequest<(MoveResult result, RoomView room)>;

public sealed class MoveHandler : IRequestHandler<MoveCommand, (MoveResult result, RoomView room)>
{
    private readonly GameFacade _game;
    private readonly Ports.IGameRepository _repo;

    public MoveHandler(GameFacade game, Ports.IGameRepository repo)
    {
        _game = game;
        _repo = repo;
    }

    public async Task<(MoveResult result, RoomView room)> Handle(MoveCommand request, CancellationToken cancellationToken)
    {
        var state = await _repo.LoadAsync(request.SessionId, cancellationToken)
                    ?? throw new InvalidOperationException("Session not found");

        var result = _game.Move(state, request.Direction);
        await _repo.SaveAsync(request.SessionId, state, cancellationToken);
        return result;
    }
}
