using SimpleSud.Application.Views;
using SimpleMediator;

namespace SimpleSud.Application.Requests.Commands;

public sealed record PickUpCommand(string SessionId, string? ItemDescription) : IRequest<(PickUpResult result, RoomView room)>;
public sealed class PickUpHandler : IRequestHandler<PickUpCommand, (PickUpResult result, RoomView room)>
{
    private readonly GameFacade _game;
    private readonly Ports.IGameRepository _repo;

    public PickUpHandler(GameFacade game, Ports.IGameRepository repo)
    {
        _game = game;
        _repo = repo;
    }

    public async Task<(PickUpResult result, RoomView room)> Handle(PickUpCommand request, CancellationToken cancellationToken)
    {
        var state = await _repo.LoadAsync(request.SessionId, cancellationToken)
                    ?? throw new InvalidOperationException("Session not found");
        var result = _game.PickUp(state, request.ItemDescription);
        await _repo.SaveAsync(request.SessionId, state, cancellationToken);
        return result;
    }
}
