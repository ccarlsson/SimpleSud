using SimpleSud.Core;

namespace SimpleSud.Application;

public static class WorldFactory
{
    public static Map CreateDefaultWorld()
    {
        var builder = new MapBuilder();

        var (hallId, _) = builder.AddRoom("Hall");
        var (corrId, _) = builder.AddRoom("Korridor");
        var (armoryId, _) = builder.AddRoom("Vapenkammare");

        builder.Connect(hallId, Direction.North, corrId);
        builder.Connect(corrId, Direction.East, armoryId, locked: true, keyId: "armory-key", description: "En kraftig järndörr.");

        return builder.Build();
    }
}
