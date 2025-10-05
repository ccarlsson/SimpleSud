using SimpleMediator;

namespace SimpleSud.Application.Requests.Commands;

public sealed record StartNewGameCommand : IRequest<string>;

public sealed class StartNewGameHandler : IRequestHandler<StartNewGameCommand, string>
{
    private readonly GameFacade _game;
    private readonly Ports.IGameRepository _repo;

    public StartNewGameHandler(GameFacade game, Ports.IGameRepository repo)
    {
        _game = game;
        _repo = repo;
    }

    public async Task<string> Handle(StartNewGameCommand request, CancellationToken cancellationToken)
    {
        var baseState = _game.StartNewGame();
        var sessionId = Guid.NewGuid().ToString("N");
        var state = new GameState
        {
            SessionId = sessionId,
            Map = baseState.Map,
            PlayerState = baseState.PlayerState
        };
        await _repo.SaveAsync(sessionId, state, cancellationToken);
        return sessionId;
    }
}
