namespace SimpleSud.Core;

public record Room(
    RoomId Id,
    string Name,
    List<Monster> Monsters,
    List<Loot> Loots,
    Dictionary<Direction, Exit> Exits
) : GameObject(Name);
