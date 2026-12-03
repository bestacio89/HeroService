namespace HeroService.Persistence.Seeding;

internal sealed record HeroSkillSeedDefinition(
    string PassiveSkillName,
    string PrimarySkillName,
    string SecondarySkillName,
    string TertiarySkillName,
    string UltimateSkillName);
