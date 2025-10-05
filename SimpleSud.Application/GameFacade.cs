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
            [.. room.Exits.Keys],
            [.. room.Loots.Select(l => l.Description)],
            [.. room.Monsters.Select(m => m.Name)]
        );
    }

    public PlayerView GetPlayerView(GameState state)
    {
        var p = state.PlayerState.Player;
        return new PlayerView(p.Name, p.Health, p.Damage, p.Defence, p.HitChance, p.Inventory.Select(i => i.Description).ToList());
    }

    public (MoveResult result, RoomView room) Move(GameState state, Direction dir)
    {
        var result = state.Map.TryMove(state.PlayerState, dir);
        return (result, GetRoomView(state));
    }

    public (PickUpResult result, RoomView room) PickUp(GameState state, string? description)
    {
        var room = state.Map.Get(state.PlayerState.CurrentRoom);

        if (room.Loots.Count == 0)
        {
            return (new PickUpResult(PickUpStatus.NoneAvailable), GetRoomView(state));
        }

        if (string.IsNullOrWhiteSpace(description) || description.Equals("all", StringComparison.OrdinalIgnoreCase))
        {
            var count = room.Loots.Count;
            state.PlayerState.Player.Inventory.AddRange(room.Loots);
            room.Loots.Clear();
            return (new PickUpResult(PickUpStatus.PickedAll, Count: count), GetRoomView(state));
        }

        var loot = room.Loots.FirstOrDefault(l => string.Equals(l.Description, description, StringComparison.OrdinalIgnoreCase));
        if (loot is null)
        {
            return (new PickUpResult(PickUpStatus.NotFound, Description: description), GetRoomView(state));
        }

        room.Loots.Remove(loot);
        state.PlayerState.Player.Inventory.Add(loot);
        return (new PickUpResult(PickUpStatus.PickedOne, Count: 1, Description: loot.Description), GetRoomView(state));
    }

    public (AttackResult result, RoomView room) Attack(GameState state, string monsterName)
    {
        var room = state.Map.Get(state.PlayerState.CurrentRoom);
        var events = new List<AttackEvent>();
        var monster = room.Monsters.FirstOrDefault(m => string.Equals(m.Name, monsterName, StringComparison.OrdinalIgnoreCase));
        if (monster is null)
        {
            events.Add(new AttackEvent(AttackStatus.NotFound, MonsterName: monsterName));
            return (new AttackResult([.. events]), GetRoomView(state));
        }

        var player = state.PlayerState.Player;

        // Player attacks
        var hitChance = Math.Clamp(player.HitChance - monster.Defence, 5, 95);
        var roll = _rng.Next(1, 101); // 1..100
        if (roll <= hitChance)
        {
            var dmg = Math.Max(1, player.Damage - monster.Defence);
            var newHp = monster.Health - dmg;
            events.Add(new AttackEvent(AttackStatus.PlayerHit, MonsterName: monster.Name, Amount: dmg));
            if (newHp <= 0)
            {
                events.Add(new AttackEvent(AttackStatus.MonsterKilled, MonsterName: monster.Name));
                // Drop loot
                if (monster.Loot is not null)
                {
                    room.Loots.Add(monster.Loot);
                    events.Add(new AttackEvent(AttackStatus.MonsterKilled, MonsterName: monster.Name, LootDescription: monster.Loot.Description));
                }
                // Remove monster
                room.Monsters.Remove(monster);
                return (new AttackResult([.. events]), GetRoomView(state));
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
            events.Add(new AttackEvent(AttackStatus.PlayerMiss, MonsterName: monster.Name));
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
                events.Add(new AttackEvent(AttackStatus.MonsterHit, MonsterName: monster.Name, Amount: mDmg, PlayerHealth: player.Health));
                if (player.Health <= 0)
                {
                    events.Add(new AttackEvent(AttackStatus.PlayerDied));
                }
            }
            else
            {
                events.Add(new AttackEvent(AttackStatus.MonsterMiss, MonsterName: monster.Name));
            }
        }

        return (new AttackResult([.. events]), GetRoomView(state));
    }
}
