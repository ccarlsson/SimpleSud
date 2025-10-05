namespace SimpleSud.Core;

public enum MoveStatus
{
    Success,
    NoExit,
    Locked
}

public readonly record struct MoveResult(
    MoveStatus Status,
    Direction Direction,
    RoomId? Target = null,
    string? RequiredKeyId = null)
{
    public bool IsSuccess => Status == MoveStatus.Success;
}

public class Map
{
    public RoomId Start { get; set; }
    public Dictionary<RoomId, Room> Rooms { get; } = [];

    public Room Get(RoomId id) => Rooms[id];

    // Domain logic only: returns a domain result instead of UI text
    public MoveResult TryMove(PlayerState state, Direction dir)
    {
        var room = Get(state.CurrentRoom);
        if (!room.Exits.TryGetValue(dir, out var exit))
        {
            return new MoveResult(MoveStatus.NoExit, dir);
        }
        // Locked unless player has the required key (if any)
        if (exit.Locked && (exit.KeyId is null || !state.HasKey(exit.KeyId)))
        {
            return new MoveResult(MoveStatus.Locked, dir, RequiredKeyId: exit.KeyId);
        }

        state.CurrentRoom = exit.Target;
        return new MoveResult(MoveStatus.Success, dir, Target: exit.Target);
    }
}
