using SimpleSud.Application.Views;
using SimpleMediator;

namespace SimpleSud.Application.Requests.Queries;

public sealed record GetRoomViewQuery(string SessionId) : IRequest<RoomView>;

public sealed class GetRoomViewHandler(GameFacade game, Ports.IGameRepository repo) : IRequestHandler<GetRoomViewQuery, RoomView>
{
    public async Task<RoomView> Handle(GetRoomViewQuery request, CancellationToken cancellationToken)
    {
        var state = await repo.LoadAsync(request.SessionId, cancellationToken)
                    ?? throw new InvalidOperationException("Session not found");
        return game.GetRoomView(state);
    }
}
