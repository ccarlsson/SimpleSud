namespace SimpleSud.Core;

public record GameObject(string Description);

// Characters and entities
public record Character(string Name, int Health, int Damage, int Defence, int HitChance) : GameObject(Name);
public record Monster(string Name, int Health, int Damage, int Defence, int HitChance, Loot? Loot) : GameObject(Name);
public record Player(string Name, int Health, int Damage, int Defence, int HitChance, List<Loot> Inventory) : GameObject(Name); 