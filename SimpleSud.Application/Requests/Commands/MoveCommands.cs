using SimpleMediator;
using SimpleSud.Application.Views;
using SimpleSud.Core;

namespace SimpleSud.Application.Requests.Commands;

public sealed record MoveCommand(string SessionId, Direction Direction) : IRequest<(MoveResult result, RoomView room)>;

public sealed class MoveHandler(GameFacade game, Ports.IGameRepository repo) : IRequestHandler<MoveCommand, (MoveResult result, RoomView room)>
{
    public async Task<(MoveResult result, RoomView room)> Handle(MoveCommand request, CancellationToken cancellationToken)
    {
        var state = await repo.LoadAsync(request.SessionId, cancellationToken)
                    ?? throw new InvalidOperationException("Session not found");

        var result = game.Move(state, request.Direction);
        await repo.SaveAsync(request.SessionId, state, cancellationToken);
        return result;
    }
}
