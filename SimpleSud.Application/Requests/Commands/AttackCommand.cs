using SimpleSud.Application.Views;
using SimpleMediator;

namespace SimpleSud.Application.Requests.Commands;

public sealed record AttackCommand(string SessionId, string MonsterName) : IRequest<(AttackResult result, RoomView room)>;

public sealed class AttackHandler(GameFacade game, Ports.IGameRepository repo) : IRequestHandler<AttackCommand, (AttackResult result, RoomView room)>
{
    public async Task<(AttackResult result, RoomView room)> Handle(AttackCommand request, CancellationToken cancellationToken)
    {
        var state = await repo.LoadAsync(request.SessionId, cancellationToken)
                    ?? throw new InvalidOperationException("Session not found");
        var result = game.Attack(state, request.MonsterName);
        await repo.SaveAsync(request.SessionId, state, cancellationToken);
        return result;
    }
}
