namespace SimpleSud.Core;

public class PlayerState
{
    public Player Player { get; set; } = null!;
    public RoomId CurrentRoom { get; set; }
    public bool HasKey(string keyId) => Player.Inventory.Any(l => l.Description == keyId);
}
