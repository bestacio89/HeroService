using HeroService.Persistence.Seeding;

namespace HeroService.Testing.Persistence.Integration;

public sealed class HeroSeedCatalogTests
{
  [Fact]
  public void All_ContainsThirtyUniqueHeroesInOriginalSeedOrder()
  {
    var definitions = HeroSeedCatalog.All;

    Assert.Equal(30, definitions.Count);
    Assert.Equal(30, definitions.Select(definition => definition.Name).Distinct(StringComparer.Ordinal).Count());
    Assert.Equal(
        new[]
        {
          "Thor", "Ares", "Guan Yu", "Ogun", "Susanoo",
          "Loki", "Set", "Kali", "Camazotz", "Nyx",
          "Zeus", "Ra", "Agni", "Raijin", "Marduk",
          "Herakles", "Ymir", "Geb", "Kumbhakarna", "Gilgamesh",
          "Freyja", "Isis", "Aphrodite", "Guanyin", "Brigid",
          "Artemis", "Rama", "Houyi", "Ullr", "Neith"
        },
        definitions.Select(definition => definition.Name));
  }

  [Fact]
  public void All_ContainsFiveHeroesPerClass()
  {
    var classCounts = HeroSeedCatalog.All
        .GroupBy(definition => definition.HeroClass, StringComparer.Ordinal)
        .ToDictionary(group => group.Key, group => group.Count(), StringComparer.Ordinal);

    Assert.Equal(6, classCounts.Count);
    Assert.All(classCounts.Values, count => Assert.Equal(5, count));
  }

  [Fact]
  public void All_PreservesRepresentativeCombatIdentityAndNarrativeValues()
  {
    var definitions = HeroSeedCatalog.All.ToDictionary(definition => definition.Name, StringComparer.Ordinal);

    Assert.Equal(
        new HeroBaseStatsSeedDefinition(
            2750f, 400f, 78f, 0f, 0.0f, 0.92f, 1.0f, 0.08f, 1.8f,
            30f, 26f, 0.02f, 1.0f, 3.6f, 1.8f, 0.0f, 7.0f),
        definitions["Thor"].BaseStats);
    Assert.Equal("Warrior", definitions["Thor"].HeroClass);
    Assert.Equal("Divine", definitions["Thor"].Archetype);
    Assert.Equal("Norse", definitions["Thor"].Mythology);
    Assert.Equal("Europe", definitions["Thor"].Culture);
    Assert.Equal(
        new HeroSkillSeedDefinition(
            "Static Charge", "Thunder Strike", "Hammer's Call", "Mjolnir Blows", "Asgard's Wrath"),
        definitions["Thor"].SkillKit);
    Assert.Equal("Defender of Midgard", definitions["Thor"].Lore.Title);

    Assert.Equal(0.0f, definitions["Zeus"].BaseStats.BaseIgnoreEnemyDefense);
    Assert.Equal("Mage", definitions["Zeus"].HeroClass);
    Assert.Equal("Sky's Wrath", definitions["Zeus"].SkillKit.UltimateSkillName);
    Assert.Equal("The Weaver-Huntress", definitions["Neith"].Lore.Title);
  }

  [Fact]
  public void All_CannotBeModifiedThroughCollectionInterface()
  {
    var definitions = HeroSeedCatalog.All;
    var mutableView = Assert.IsAssignableFrom<IList<HeroSeedDefinition>>(definitions);

    Assert.Throws<NotSupportedException>(() => mutableView.Add(definitions[0]));
  }

  [Fact]
  public void All_ContainsCompleteSkillAndLoreDefinitions()
  {
    Assert.All(HeroSeedCatalog.All, definition =>
    {
      Assert.All(
          new[]
          {
            definition.SkillKit.PassiveSkillName,
            definition.SkillKit.PrimarySkillName,
            definition.SkillKit.SecondarySkillName,
            definition.SkillKit.TertiarySkillName,
            definition.SkillKit.UltimateSkillName
          },
          skillName => Assert.False(string.IsNullOrWhiteSpace(skillName)));

      Assert.False(string.IsNullOrWhiteSpace(definition.Lore.Title));
      Assert.False(string.IsNullOrWhiteSpace(definition.Lore.Description));
      Assert.False(string.IsNullOrWhiteSpace(definition.Lore.Background));
    });
  }
}
