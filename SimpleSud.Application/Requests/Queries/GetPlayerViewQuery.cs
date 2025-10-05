using SimpleSud.Application.Views;
using SimpleMediator;

namespace SimpleSud.Application.Requests.Queries;

public sealed record GetPlayerViewQuery(string SessionId) : IRequest<PlayerView>;

public sealed class GetRoomViewHandler : IRequestHandler<GetRoomViewQuery, RoomView>
{
    private readonly GameFacade _game;
    private readonly Ports.IGameRepository _repo;

    public GetRoomViewHandler(GameFacade game, Ports.IGameRepository repo)
    {
        _game = game;
        _repo = repo;
    }

    public async Task<RoomView> Handle(GetRoomViewQuery request, CancellationToken cancellationToken)
    {
        var state = await _repo.LoadAsync(request.SessionId, cancellationToken)
                    ?? throw new InvalidOperationException("Session not found");
        return _game.GetRoomView(state);
    }
}
