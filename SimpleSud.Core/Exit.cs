namespace SimpleSud.Core;

public record Exit(Direction Direction, RoomId Target, bool Locked = false, string? KeyId = null, string? Description = null);
