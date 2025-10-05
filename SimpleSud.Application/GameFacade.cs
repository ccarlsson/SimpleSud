using SimpleSud.Core;
using SimpleSud.Application.Views;

namespace SimpleSud.Application;

public class GameFacade
{
    private readonly Ports.IRng _rng;
    private readonly Ports.IClock _clock;
    private readonly Ports.IGameRepository _repo;

    public GameFacade(Ports.IRng rng, Ports.IClock clock, Ports.IGameRepository repo)
    {
        _rng = rng;
        _clock = clock;
        _repo = repo;
    }

    public GameState StartNewGame()
    {
        var map = WorldFactory.CreateDefaultWorld();
        var player = new Player("Hjälte", 100, 10, 5, 75, new List<Loot>
        {
            new Loot("armory-key", 0, 0, 0, 0)
        });
        var state = new GameState
        {
            SessionId = string.Empty,
            Map = map,
            PlayerState = new PlayerState { Player = player, CurrentRoom = map.Start }
        };
        return state;
    }

    public RoomView GetRoomView(GameState state)
    {
        var room = state.Map.Get(state.PlayerState.CurrentRoom);
        return new RoomView(
            room.Name,
            room.Exits.Keys.Select(d => d.ToString()).ToList(),
            room.Loots.Select(l => l.Description).ToList(),
            room.Monsters.Select(m => m.Name).ToList()
        );
    }

    public PlayerView GetPlayerView(GameState state)
    {
        var p = state.PlayerState.Player;
        return new PlayerView(p.Name, p.Health, p.Damage, p.Defence, p.HitChance, p.Inventory.Select(i => i.Description).ToList());
    }

    public (GameMessage[] messages, RoomView room) Move(GameState state, Direction dir)
    {
        if (state.Map.TryMove(state.PlayerState, dir, out var message))
        {
            return ([new GameMessage(message, "info")], GetRoomView(state));
        }
        return ([new GameMessage(message, "warn")], GetRoomView(state));
    }

    public (GameMessage[] messages, RoomView room) PickUp(GameState state, string? description)
    {
        var room = state.Map.Get(state.PlayerState.CurrentRoom);
        var msgs = new List<GameMessage>();

        if (room.Loots.Count == 0)
        {
            msgs.Add(new("Här finns inget att plocka upp.", "warn"));
            return (msgs.ToArray(), GetRoomView(state));
        }

        if (string.IsNullOrWhiteSpace(description) || description.Equals("all", StringComparison.OrdinalIgnoreCase))
        {
            var count = room.Loots.Count;
            state.PlayerState.Player.Inventory.AddRange(room.Loots);
            room.Loots.Clear();
            msgs.Add(new($"Du plockar upp {count} föremål.", "info"));
            return (msgs.ToArray(), GetRoomView(state));
        }

        var loot = room.Loots.FirstOrDefault(l => string.Equals(l.Description, description, StringComparison.OrdinalIgnoreCase));
        if (loot is null)
        {
            msgs.Add(new($"Hittar inget '{description}'.", "warn"));
            return (msgs.ToArray(), GetRoomView(state));
        }

        room.Loots.Remove(loot);
        state.PlayerState.Player.Inventory.Add(loot);
        msgs.Add(new($"Du plockar upp {loot.Description}.", "info"));
        return (msgs.ToArray(), GetRoomView(state));
    }

    public (GameMessage[] messages, RoomView room) Attack(GameState state, string monsterName)
    {
        var room = state.Map.Get(state.PlayerState.CurrentRoom);
        var msgs = new List<GameMessage>();
        var monster = room.Monsters.FirstOrDefault(m => string.Equals(m.Name, monsterName, StringComparison.OrdinalIgnoreCase));
        if (monster is null)
        {
            msgs.Add(new($"Ingen fiende med namnet '{monsterName}'.", "warn"));
            return (msgs.ToArray(), GetRoomView(state));
        }

        var player = state.PlayerState.Player;

        // Player attacks
        var hitChance = Math.Clamp(player.HitChance - monster.Defence, 5, 95);
        var roll = _rng.Next(1, 101); // 1..100
        if (roll <= hitChance)
        {
            var dmg = Math.Max(1, player.Damage - monster.Defence);
            var newHp = monster.Health - dmg;
            msgs.Add(new($"Du träffar {monster.Name} för {dmg} skada.", "info"));
            if (newHp <= 0)
            {
                msgs.Add(new($"{monster.Name} faller!", "info"));
                // Drop loot
                if (monster.Loot is not null)
                {
                    room.Loots.Add(monster.Loot);
                    msgs.Add(new($"{monster.Name} tappar {monster.Loot.Description}.", "info"));
                }
                // Remove monster
                room.Monsters.Remove(monster);
                return (msgs.ToArray(), GetRoomView(state));
            }
            else
            {
                // Update monster HP (records are immutable; replace entry)
                var idx = room.Monsters.IndexOf(monster);
                var updated = monster with { Health = newHp };
                room.Monsters[idx] = updated;
                monster = updated;
            }
        }
        else
        {
            msgs.Add(new($"Du missar {monster.Name}.", "info"));
        }

        // Monster counterattacks if alive
        if (room.Monsters.Contains(monster))
        {
            var mHitChance = Math.Clamp(monster.HitChance - player.Defence, 5, 95);
            var mRoll = _rng.Next(1, 101);
            if (mRoll <= mHitChance)
            {
                var mDmg = Math.Max(1, monster.Damage - player.Defence);
                player = player with { Health = player.Health - mDmg };
                state.PlayerState.Player = player;
                msgs.Add(new($"{monster.Name} träffar dig för {mDmg} skada. (HP: {player.Health})", "warn"));
                if (player.Health <= 0)
                {
                    msgs.Add(new("Du dog...", "error"));
                }
            }
            else
            {
                msgs.Add(new($"{monster.Name} missar dig.", "info"));
            }
        }

        return (msgs.ToArray(), GetRoomView(state));
    }
}
