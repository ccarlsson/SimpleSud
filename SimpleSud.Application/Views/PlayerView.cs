namespace SimpleSud.Application.Views;

public record PlayerView(string Name, int Health, int Damage, int Defence, int HitChance, IReadOnlyList<string> Inventory);
