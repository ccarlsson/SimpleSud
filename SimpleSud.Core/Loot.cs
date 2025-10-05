namespace SimpleSud.Core;

public record Loot(string Description, int PlusDefence, int PlusHitchance, int PlusDamage, int PlusHealth) : GameObject(Description);
