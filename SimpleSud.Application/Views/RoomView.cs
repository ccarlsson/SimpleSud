namespace SimpleSud.Application.Views;

using SimpleSud.Core;

public record RoomView(string Name, IReadOnlyList<Direction> Exits, IReadOnlyList<string> Loots, IReadOnlyList<string> Monsters);
