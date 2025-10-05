using Microsoft.Extensions.DependencyInjection;
using SimpleSud.Application;
using SimpleSud.Application.Ports;
using SimpleSud.Application.Requests.Commands;
using SimpleSud.Application.Requests.Queries;
using SimpleSud.Cli.Adapters;
using SimpleMediator;

var rng = new SystemRng();
var clock = new SystemClock();
var repo = new InMemoryGameRepository();

var services = new ServiceCollection()
    .AddSingleton<IRng>(rng)
    .AddSingleton<IClock>(clock)
    .AddSingleton<IGameRepository>(repo)
    .AddSingleton<GameFacade>()
    .AddSimpleMediator(typeof(StartNewGameCommand).Assembly)
    .BuildServiceProvider();

var mediator = services.GetRequiredService<IMediator>();

var sessionId = await mediator.Send(new StartNewGameCommand());

Console.WriteLine("Välkommen till SUD! Skriv n/e/s/w, u/d, look, inv, take [item|all], attack <name>, q för att avsluta.");

await Render(mediator, sessionId);

while (true)
{
    Console.Write("> ");
    var input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input)) continue;

    input = input.Trim();
    var lower = input.ToLowerInvariant();
    if (lower is "q" or "quit" or "exit") break;

    switch (lower)
    {
        case "n" or "north" or "e" or "east" or "s" or "south" or "w" or "west" or "u" or "up" or "d" or "down":
            await Move(lower); break;
        case "look" or "l":
            await Render(mediator, sessionId); break;
        case "inv" or "inventory":
            await ShowInventory(); break;
        default:
        {
            if (lower.StartsWith("take ", StringComparison.OrdinalIgnoreCase) || lower == "take")
            {
                var desc = input.Length > 5 ? input.Substring(5).Trim() : null;
                var (messages, _) = await mediator.Send(new PickUpCommand(sessionId, desc));
                foreach (var m in messages) Console.WriteLine(m.Text);
                await Render(mediator, sessionId);
                break;
            }
            if (lower.StartsWith("attack ", StringComparison.OrdinalIgnoreCase))
            {
                var target = input.Substring(7).Trim();
                if (string.IsNullOrWhiteSpace(target)) { Console.WriteLine("Vem ska du attackera?"); break; }
                var (messages, _) = await mediator.Send(new AttackCommand(sessionId, target));
                foreach (var m in messages) Console.WriteLine(m.Text);
                await Render(mediator, sessionId);
                break;
            }
            Console.WriteLine("Okänt kommando.");
            break;
        }
    }
}

async Task Move(string directionToken)
{
    var result = await mediator.Send(new MoveCommand(sessionId, directionToken));
    foreach (var m in result.messages) Console.WriteLine(m.Text);
    await Render(mediator, sessionId);
}

static async Task Render(IMediator mediator, string sessionId)
{
    var view = await mediator.Send(new GetRoomViewQuery(sessionId));
    Console.WriteLine($"\nDu är i: {view.Name}");
    Console.WriteLine($"Utgångar: {string.Join(", ", view.Exits)}");
    if (view.Loots.Count > 0) Console.WriteLine($"Loot: {string.Join(", ", view.Loots)}");
    if (view.Monsters.Count > 0) Console.WriteLine($"Fiender: {string.Join(", ", view.Monsters)}");
}

async Task ShowInventory()
{
    var p = await mediator.Send(new GetPlayerViewQuery(sessionId));
    Console.WriteLine($"Spelare: {p.Name} (HP {p.Health})");
    Console.WriteLine(p.Inventory.Count == 0 ? "Din ryggsäck är tom." : $"Ryggsäck: {string.Join(", ", p.Inventory)}");
}

