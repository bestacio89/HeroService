namespace HeroService.Persistence.Seeding;

internal sealed record HeroProgressionSeedDefinition(
    string HeroName,
    float HealthPerLevel,
    float ManaPerLevel,
    float AttackDamagePerLevel,
    float MagicDamagePerLevel,
    float ArmorPerLevel,
    float MagicResistancePerLevel,
    float AttackSpeedPerLevel,
    float CastSpeedPerLevel,
    float ResourceRegenerationPerLevel);
