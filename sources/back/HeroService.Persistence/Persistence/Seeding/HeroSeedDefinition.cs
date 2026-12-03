namespace HeroService.Persistence.Seeding;

internal sealed record HeroSeedDefinition(
    string Name,
    string HeroClass,
    string Archetype,
    string Mythology,
    string Culture,
    HeroBaseStatsSeedDefinition BaseStats,
    HeroSkillSeedDefinition SkillKit,
    HeroLoreSeedDefinition Lore);
