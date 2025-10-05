namespace SimpleSud.Application.Views;

public record RoomView(string Name, IReadOnlyList<string> Exits, IReadOnlyList<string> Loots, IReadOnlyList<string> Monsters);
