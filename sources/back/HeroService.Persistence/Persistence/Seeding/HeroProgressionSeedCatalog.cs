using System.Collections.ObjectModel;

namespace HeroService.Persistence.Seeding;

/// <summary>
/// Immutable, source-controlled progression values for the HeroService roster.
/// Values are taken verbatim from the v17 codex HeroProgressionModifiers table.
/// </summary>
internal static class HeroProgressionSeedCatalog
{
  private static readonly ReadOnlyCollection<HeroProgressionSeedDefinition> Definitions =
      Array.AsReadOnly<HeroProgressionSeedDefinition>(
      [
        new(
            "Thor", 148f, 40f, 8.2f, 0f, 3.4f, 2.6f, 0.02f, 0.01f, 0.4f),
        new(
            "Ares", 150f, 38f, 8.5f, 0f, 3.3f, 2.5f, 0.02f, 0.01f, 0.4f),
        new(
            "Guan Yu", 158f, 38f, 7.6f, 0f, 3.6f, 2.8f, 0.018f, 0.01f, 0.42f),
        new(
            "Ogun", 152f, 39f, 8.4f, 0f, 3.5f, 2.7f, 0.019f, 0.01f, 0.41f),
        new(
            "Susanoo", 142f, 44f, 7.9f, 0f, 3.2f, 2.5f, 0.023f, 0.012f, 0.44f),
        new(
            "Loki", 120f, 37f, 9.6f, 0f, 2.6f, 2.2f, 0.026f, 0.01f, 0.34f),
        new(
            "Set", 124f, 39f, 9.2f, 0f, 2.7f, 2.3f, 0.024f, 0.01f, 0.36f),
        new(
            "Kali", 122f, 38f, 9.4f, 0f, 2.65f, 2.25f, 0.025f, 0.01f, 0.35f),
        new(
            "Camazotz", 123f, 37f, 9f, 0f, 2.7f, 2.25f, 0.024f, 0.01f, 0.35f),
        new(
            "Nyx", 121f, 38f, 9.1f, 0f, 2.65f, 2.25f, 0.024f, 0.012f, 0.35f),
        new(
            "Zeus", 100f, 55f, 4.2f, 10.3f, 2.2f, 2.6f, 0.012f, 0.02f, 0.5f),
        new(
            "Ra", 113f, 55f, 4.2f, 8.9f, 2.2f, 2.6f, 0.012f, 0.02f, 0.5f),
        new(
            "Agni", 105f, 55f, 4.2f, 9.5f, 2.2f, 2.6f, 0.012f, 0.02f, 0.5f),
        new(
            "Raijin", 105f, 52f, 4.2f, 10.1f, 2.2f, 2.6f, 0.012f, 0.02f, 0.5f),
        new(
            "Marduk", 105f, 59f, 4.2f, 9.5f, 2.2f, 2.6f, 0.012f, 0.02f, 0.5f),
        new(
            "Herakles", 178f, 38f, 6.4f, 0f, 4.4f, 4f, 0.015f, 0.01f, 0.42f),
        new(
            "Ymir", 196f, 38f, 6f, 0f, 5f, 4f, 0.015f, 0.01f, 0.42f),
        new(
            "Geb", 178f, 38f, 6f, 0f, 5.1f, 4f, 0.015f, 0.01f, 0.42f),
        new(
            "Kumbhakarna", 199f, 38f, 6f, 0f, 4.6f, 4f, 0.014f, 0.01f, 0.42f),
        new(
            "Gilgamesh", 178f, 38f, 6.3f, 0f, 4.6f, 4.2f, 0.015f, 0.01f, 0.42f),
        new(
            "Freyja", 120f, 48f, 4.8f, 6f, 2.8f, 3.2f, 0.012f, 0.015f, 0.55f),
        new(
            "Isis", 120f, 48f, 4.8f, 6f, 2.8f, 3.2f, 0.012f, 0.015f, 0.6f),
        new(
            "Aphrodite", 114f, 48f, 4.8f, 6f, 2.8f, 3.2f, 0.012f, 0.015f, 0.55f),
        new(
            "Guanyin", 120f, 48f, 4.8f, 6f, 2.8f, 3.2f, 0.012f, 0.015f, 0.55f),
        new(
            "Brigid", 114f, 48f, 4.8f, 6.4f, 2.8f, 3.2f, 0.012f, 0.015f, 0.55f),
        new(
            "Artemis", 103f, 36f, 8.8f, 0f, 2.4f, 2.2f, 0.03f, 0.01f, 0.35f),
        new(
            "Rama", 108f, 36f, 9.3f, 0f, 2.4f, 2.2f, 0.03f, 0.01f, 0.35f),
        new(
            "Houyi", 108f, 36f, 8.8f, 0f, 2.4f, 2.2f, 0.028f, 0.01f, 0.35f),
        new(
            "Ullr", 103f, 36f, 8.8f, 0f, 2.4f, 2.2f, 0.03f, 0.01f, 0.35f),
        new(
            "Neith", 108f, 36f, 8.8f, 0f, 2.4f, 2.2f, 0.03f, 0.01f, 0.35f),
      ]);

  internal static IReadOnlyList<HeroProgressionSeedDefinition> All => Definitions;
}
