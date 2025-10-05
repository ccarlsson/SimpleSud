using SimpleSud.Core;

namespace SimpleSud.Application;

public static class WorldFactory
{
    public static Map CreateDefaultWorld()
    {
        var builder = new MapBuilder();

        // Hall: starting area with some basic loot
        var (hallId, _) = builder.AddRoom(
            "Hall",
            monsters: null,
            loots: new[]
            {
                new Loot("Hälsodryck", 0, 0, 0, 25),
                new Loot("Läderpansar", 2, 0, 0, 0)
            }
        );

        // Corridor: a weak monster that can drop a small potion
        var (corrId, _) = builder.AddRoom(
            "Korridor",
            monsters: new[]
            {
                new Monster("Råtta", 12, 2, 0, 55, new Loot("Liten hälsodryck", 0, 0, 0, 10))
            },
            loots: null
        );

        // Armory: stronger monster guarding better gear
        var (armoryId, _) = builder.AddRoom(
            "Vapenkammare",
            monsters: new[]
            {
                new Monster("Vakt", 35, 6, 3, 65, new Loot("Silvermynt", 0, 0, 0, 0))
            },
            loots: new[]
            {
                new Loot("Kortsvärd", 0, 0, 5, 0),
                new Loot("Ringbrynja", 3, 0, 0, 0)
            }
        );

        builder.Connect(hallId, Direction.North, corrId);
        builder.Connect(corrId, Direction.East, armoryId, locked: true, keyId: "armory-key", description: "En kraftig järndörr.");

        return builder.Build();
    }
}
