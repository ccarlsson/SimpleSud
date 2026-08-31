using Microsoft.Extensions.DependencyInjection;
using CCMediator;
using CCValidator.DependencyInjection;
using SimpleSud.Application;
using SimpleSud.Application.Validation;
using SimpleSud.Application.Ports;
using SimpleSud.Application.Requests.Commands;
using SimpleSud.Application.Requests.Queries;
using SimpleSud.Cli.Adapters;
using SimpleSud.Core;

// Ensure UTF-8 console IO for Swedish characters
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

var rng = new SystemRng();
var clock = new SystemClock();
var repo = new InMemoryGameRepository();

var services = new ServiceCollection()
    .AddSingleton<IRng>(rng)
    .AddSingleton<IClock>(clock)
    .AddSingleton<IGameRepository>(repo)
    .AddSingleton<GameFacade>()
    .AddCCMediatorWithScanning(typeof(StartNewGameCommand).Assembly)
    .AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>))
    .AddCCValidator()
    .AddValidatorsFromAssemblyContaining<AttackCommandValidator>()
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
        case "h" or "help":
            await ShowHelp(); break;

        default:
            {
                if (lower.StartsWith("take ", StringComparison.OrdinalIgnoreCase) || lower == "take")
                {
                    var desc = input.Length > 5 ? input.Substring(5).Trim() : null;
                    var (result, _) = await mediator.Send(new PickUpCommand(sessionId, desc));
                    Console.WriteLine(FormatPickUpMessage(result));
                    await Render(mediator, sessionId);
                    break;
                }
                if (lower.StartsWith("attack ", StringComparison.OrdinalIgnoreCase))
                {
                    var target = input.Substring(7).Trim();
                    if (string.IsNullOrWhiteSpace(target)) { Console.WriteLine("Vem ska du attackera?"); break; }
                    try
                    {
                        var (result, _) = await mediator.Send(new AttackCommand(sessionId, target));
                        foreach (var line in FormatAttackMessages(result)) Console.WriteLine(line);
                        await Render(mediator, sessionId);
                    }
                    catch (RequestValidationException exception)
                    {
                        Console.WriteLine(string.Join(" ", exception.Errors.Select(error => error.ErrorMessage)));
                    }
                    break;
                }
                Console.WriteLine("Okänt kommando.");
                break;
            }
    }
}

async Task ShowHelp()
{
    Console.WriteLine("Tillgängliga kommandon:");
    Console.WriteLine("  n/e/s/w - flytta i en riktning (north, east, south, west)");
    Console.WriteLine("  u/d - flytta upp eller ner (up, down)");
    Console.WriteLine("  look/l - titta runt i rummet");
    Console.WriteLine("  inv - visa din inventarie");
    Console.WriteLine("  take [item|all] - plocka upp ett föremål eller allt");
    Console.WriteLine("  attack <name> - attackera en fiende");
    Console.WriteLine("  h/help - visa denna hjälp");
    Console.WriteLine("  q/quit/exit - avsluta spelet");
}

async Task Move(string directionToken)
{
    if (!TryParseDirection(directionToken, out var dir))
    {
        Console.WriteLine("Okänd riktning.");
        return;
    }

    var response = await mediator.Send(new MoveCommand(sessionId, dir));
    Console.WriteLine(FormatMoveMessage(response.result));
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

static bool TryParseDirection(string token, out Direction dir)
{
    dir = default;
    if (string.IsNullOrWhiteSpace(token)) return false;
    var t = token.Trim().ToLowerInvariant();
    switch (t)
    {
        case "n":
        case "north":
            dir = Direction.North; return true;
        case "e":
        case "east":
            dir = Direction.East; return true;
        case "s":
        case "south":
            dir = Direction.South; return true;
        case "w":
        case "west":
            dir = Direction.West; return true;
        case "u":
        case "up":
            dir = Direction.Up; return true;
        case "d":
        case "down":
            dir = Direction.Down; return true;
        default:
            return false;
    }
}

static string FormatMoveMessage(MoveResult result) => result.Status switch
{
    MoveStatus.Success => $"Du går {result.Direction}.",
    MoveStatus.NoExit => "Ingen utgång åt det hållet.",
    MoveStatus.Locked => result.RequiredKeyId is string key
                            ? $"Dörren är låst. Du behöver {key}."
                            : "Dörren är låst.",
    _ => string.Empty
};

static string FormatPickUpMessage(PickUpResult result) => result.Status switch
{
    PickUpStatus.NoneAvailable => "Här finns inget att plocka upp.",
    PickUpStatus.PickedAll => $"Du plockar upp {result.Count} föremål.",
    PickUpStatus.NotFound => $"Hittar inget '{result.Description}'.",
    PickUpStatus.PickedOne => $"Du plockar upp {result.Description}.",
    _ => string.Empty
};

static IEnumerable<string> FormatAttackMessages(AttackResult result)
{
    foreach (var e in result.Events)
    {
        switch (e.Status)
        {
            case AttackStatus.NotFound:
                yield return $"Ingen fiende med namnet '{e.MonsterName}'."; break;
            case AttackStatus.PlayerMiss:
                yield return $"Du missar {e.MonsterName}."; break;
            case AttackStatus.PlayerHit:
                yield return $"Du träffar {e.MonsterName} för {e.Amount} skada."; break;
            case AttackStatus.MonsterKilled:
                if (!string.IsNullOrWhiteSpace(e.LootDescription))
                    yield return $"{e.MonsterName} tappar {e.LootDescription}.";
                else
                    yield return $"{e.MonsterName} faller!";
                break;
            case AttackStatus.MonsterMiss:
                yield return $"{e.MonsterName} missar dig."; break;
            case AttackStatus.MonsterHit:
                yield return $"{e.MonsterName} träffar dig för {e.Amount} skada. (HP: {e.PlayerHealth})"; break;
            case AttackStatus.PlayerDied:
                yield return "Du dog..."; break;
        }
    }
}

