using SimpleSud.Application.Views;
using SimpleMediator;

namespace SimpleSud.Application.Requests.Commands;

public sealed record AttackCommand(string SessionId, string MonsterName) : IRequest<(GameMessage[] messages, RoomView room)>;

public sealed class AttackHandler : IRequestHandler<AttackCommand, (GameMessage[] messages, RoomView room)>
{
    private readonly GameFacade _game;
    private readonly Ports.IGameRepository _repo;

    public AttackHandler(GameFacade game, Ports.IGameRepository repo)
    {
        _game = game;
        _repo = repo;
    }

    public async Task<(GameMessage[] messages, RoomView room)> Handle(AttackCommand request, CancellationToken cancellationToken)
    {
        var state = await _repo.LoadAsync(request.SessionId, cancellationToken)
                    ?? throw new InvalidOperationException("Session not found");
        var result = _game.Attack(state, request.MonsterName);
        await _repo.SaveAsync(request.SessionId, state, cancellationToken);
        return result;
    }
}
