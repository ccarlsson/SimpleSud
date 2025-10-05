namespace SimpleSud.Application;

public enum AttackStatus
{
    NotFound,
    PlayerMiss,
    PlayerHit,
    MonsterKilled,
    MonsterMiss,
    MonsterHit,
    PlayerDied
}

public readonly record struct AttackEvent(
    AttackStatus Status,
    string? MonsterName = null,
    int Amount = 0,
    int PlayerHealth = 0,
    string? LootDescription = null
);

public readonly record struct AttackResult(
    AttackEvent[] Events
)
{
    public bool PlayerIsDead => Events.Any(e => e.Status == AttackStatus.PlayerDied);
}
