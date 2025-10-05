namespace SimpleSud.Core;

public enum Direction { North, East, South, West, Up, Down }

public readonly record struct RoomId(Guid Value)
{
    public static RoomId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}

public record Exit(Direction Direction, RoomId Target, bool Locked = false, string? KeyId = null, string? Description = null);

public record Room(
    RoomId Id,
    string Name,
    List<Monster> Monsters,
    List<Loot> Loots,
    Dictionary<Direction, Exit> Exits
) : GameObject(Name);

public class PlayerState
{
    public Player Player { get; set; }
    public RoomId CurrentRoom { get; set; }
    public bool HasKey(string keyId) => Player.Inventory.Any(l => l.Description == keyId);
}

public class Map
{
    public RoomId Start { get; set; }
    public Dictionary<RoomId, Room> Rooms { get; } = new();

    public Room Get(RoomId id) => Rooms[id];

    public bool TryMove(PlayerState state, Direction dir, out string message)
    {
        var room = Get(state.CurrentRoom);
        if (!room.Exits.TryGetValue(dir, out var exit))
        {
            message = "Ingen utgång åt det hållet.";
            return false;
        }
        if (exit.Locked && (exit.KeyId is not null && !state.HasKey(exit.KeyId)))
        {
            message = "Dörren är låst.";
            return false;
        }
        
        
        state.CurrentRoom = exit.Target;
        message = $"Du går {dir}.";
        return true;
    }
}

public class MapBuilder
{
    private readonly Map _map = new();

    public (RoomId id, Room room) AddRoom(string name, IEnumerable<Monster>? monsters = null, IEnumerable<Loot>? loots = null)
    {
        var id = RoomId.New();
        var room = new Room(id, name, monsters?.ToList() ?? new(), loots?.ToList() ?? new(), new());
        _map.Rooms[id] = room;
        if (_map.Rooms.Count == 1) _map.Start = id;
        return (id, room);
    }

    public void Connect(RoomId from, Direction dir, RoomId to, bool bidirectional = true, bool locked = false, string? keyId = null, string? description = null)
    {
        var fromRoom = _map.Get(from);
        fromRoom.Exits[dir] = new Exit(dir, to, locked, keyId, description);

        if (bidirectional)
        {
            var opposite = dir switch
            {
                Direction.North => Direction.South,
                Direction.South => Direction.North,
                Direction.East => Direction.West,
                Direction.West => Direction.East,
                Direction.Up => Direction.Down,
                Direction.Down => Direction.Up,
                _ => dir
            };
            var toRoom = _map.Get(to);
            toRoom.Exits[opposite] = new Exit(opposite, from, locked, keyId, description);
        }
    }

    public Map Build() => _map;
}
