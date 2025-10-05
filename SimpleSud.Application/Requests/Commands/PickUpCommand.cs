using SimpleSud.Application.Views;
using SimpleMediator;

namespace SimpleSud.Application.Requests.Commands;

public sealed record PickUpCommand(string SessionId, string? ItemDescription) : IRequest<(PickUpResult result, RoomView room)>;

public sealed class PickUpHandler(GameFacade game, Ports.IGameRepository repo) : IRequestHandler<PickUpCommand, (PickUpResult result, RoomView room)>
{
    public async Task<(PickUpResult result, RoomView room)> Handle(PickUpCommand request, CancellationToken cancellationToken)
    {
        var state = await repo.LoadAsync(request.SessionId, cancellationToken)
                    ?? throw new InvalidOperationException("Session not found");
        var result = game.PickUp(state, request.ItemDescription);
        await repo.SaveAsync(request.SessionId, state, cancellationToken);
        return result;
    }
}
