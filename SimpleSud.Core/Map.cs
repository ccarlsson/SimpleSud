namespace SimpleSud.Core;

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
