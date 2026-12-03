namespace HeroService.Persistence.Seeding;

internal readonly record struct HeroBaseStatsSeedDefinition(
    float BaseHealth,
    float BaseMana,
    float BaseAttackDamage,
    float BaseMagicDamage,
    float BaseIgnoreEnemyDefense,
    float BaseAttackSpeed,
    float BaseCastSpeed,
    float BaseCritChance,
    float BaseCritDamageMultiplier,
    float BaseArmor,
    float BaseMagicResistance,
    float BaseDamageReduction,
    float BaseShieldStrengthMultiplier,
    float BaseMovementSpeed,
    float BaseAttackRange,
    float BaseCooldownReduction,
    float BaseResourceRegeneration);
