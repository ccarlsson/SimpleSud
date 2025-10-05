using SimpleSud.Application.Views;
using SimpleMediator;

namespace SimpleSud.Application.Requests.Queries;

public sealed record GetPlayerViewQuery(string SessionId) : IRequest<PlayerView>;

public sealed class GetPlayerViewHandler(GameFacade game, Ports.IGameRepository repo) : IRequestHandler<GetPlayerViewQuery, PlayerView>
{
    public async Task<PlayerView> Handle(GetPlayerViewQuery request, CancellationToken cancellationToken)
    {
        var state = await repo.LoadAsync(request.SessionId, cancellationToken)
                    ?? throw new InvalidOperationException("Session not found");
        return game.GetPlayerView(state);
    }
}