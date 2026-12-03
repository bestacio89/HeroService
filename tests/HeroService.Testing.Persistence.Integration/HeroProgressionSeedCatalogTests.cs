using FluentAssertions;
using HeroService.Persistence.Seeding;

namespace HeroService.Testing.Persistence.Integration;

public sealed class HeroProgressionSeedCatalogTests
{
  [Fact]
  public void All_ContainsThirtyUniqueHeroDefinitionsInSeedOrder()
  {
    var definitions = HeroProgressionSeedCatalog.All;

    definitions.Should().HaveCount(30);
    definitions.Select(definition => definition.HeroName)
        .Should().OnlyHaveUniqueItems();

    definitions.Select(definition => definition.HeroName)
        .Should().ContainInOrder(
            "Thor", "Ares", "Guan Yu", "Ogun", "Susanoo",
            "Loki", "Set", "Kali", "Camazotz", "Nyx",
            "Zeus", "Ra", "Agni", "Raijin", "Marduk",
            "Herakles", "Ymir", "Geb", "Kumbhakarna", "Gilgamesh",
            "Freyja", "Isis", "Aphrodite", "Guanyin", "Brigid",
            "Artemis", "Rama", "Houyi", "Ullr", "Neith");
  }

  [Fact]
  public void All_PreservesRepresentativeProgressionValues()
  {
    var definitions = HeroProgressionSeedCatalog.All
        .ToDictionary(definition => definition.HeroName);

    definitions["Thor"].Should().BeEquivalentTo(new HeroProgressionSeedDefinition(
        "Thor", 148f, 40f, 8.2f, 0f, 3.4f, 2.6f, 0.02f, 0.01f, 0.4f));

    definitions["Zeus"].Should().BeEquivalentTo(new HeroProgressionSeedDefinition(
        "Zeus", 100f, 55f, 4.2f, 10.3f, 2.2f, 2.6f, 0.012f, 0.02f, 0.5f));

    definitions["Brigid"].Should().BeEquivalentTo(new HeroProgressionSeedDefinition(
        "Brigid", 114f, 48f, 4.8f, 6.4f, 2.8f, 3.2f, 0.012f, 0.015f, 0.55f));

    definitions["Neith"].Should().BeEquivalentTo(new HeroProgressionSeedDefinition(
        "Neith", 108f, 36f, 8.8f, 0f, 2.4f, 2.2f, 0.03f, 0.01f, 0.35f));
  }

  [Fact]
  public void All_IsReadOnly()
  {
    var definitions = HeroProgressionSeedCatalog.All;

    definitions.Should().BeAssignableTo<IReadOnlyList<HeroProgressionSeedDefinition>>();
    definitions.Should().NotBeAssignableTo<IList<HeroProgressionSeedDefinition>>();
  }
}
