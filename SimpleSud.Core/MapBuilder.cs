namespace SimpleSud.Core;

public class MapBuilder
{
    private readonly Map _map = new();

    public (RoomId id, Room room) AddRoom(string name, IEnumerable<Monster>? monsters = null, IEnumerable<Loot>? loots = null)
    {
        var id = RoomId.New();
        var room = new Room(id, name, monsters?.ToList() ?? [], loots?.ToList() ?? [], []);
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
