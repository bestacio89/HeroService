using HeroService.Persistence.Seeding;

namespace HeroService.Testing.Persistence.Integration;

public sealed class SkillSeedCatalogTests
{
  [Fact]
  public void SeedGroups_PreserveTheOriginalClassOrder()
  {
    Assert.Equal(
        new[] { "Warrior", "Assassin", "Mage", "Tank", "Support", "Ranger" },
        SkillSeeder.SeedGroupOrder);
  }

  [Fact]
  public void SeedGroups_ContainOneGroupForEachHeroClass()
  {
    Assert.Equal(6, SkillSeeder.SeedGroupOrder.Count);
    Assert.Equal(
        new[] { "Warrior", "Assassin", "Mage", "Tank", "Support", "Ranger" }.ToHashSet(StringComparer.Ordinal),
        SkillSeeder.SeedGroupOrder.ToHashSet(StringComparer.Ordinal));
  }
}
