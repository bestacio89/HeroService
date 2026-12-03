using Franz.Common.Business.Domain.Factories;
using Franz.Common.Business.Repositories;
using Franz.Common.Mediator.Pipelines.Core;
using HeroService.Contracts.Persistence;
using HeroService.Contracts.Persistence.Heroes;
using HeroService.Domain.Heroes.Affiliations;
using HeroService.Domain.Heroes.Affiliations.Classifications;
using HeroService.Domain.Heroes.Core;
using HeroService.Domain.Heroes.Core.Skills;
using HeroService.Domain.Heroes.Skills;
using HeroService.Persistence.Persistence.Seeding;

namespace HeroService.Persistence.Seeding;

/// <summary>
/// Seeds the full 30-hero roster (5 per class x 6 classes), translated and
/// mapped from "codex_heros_v17".
///
/// NOTE: HeroBaseStats.Define requires baseIgnoreEnemyDefense (0.0-1.0), which
/// the codex does not provide (its 16-stat table predates this field). Every
/// hero defaults to 0.0 below -- flag for design review, not an invented
/// balance choice.
///
/// Depends on IdentitySeeder (Order 2) and SkillSeeder (Order 3) having run first.
/// </summary>
public sealed class HeroSeeder : ISeeder
{
  public int Order => 4;

  private readonly IEntityFactory<Guid, Hero> _heroFactory;
  private readonly IEntityFactory<Guid, HeroBaseStats> _statsFactory;
  private readonly IEntityFactory<Guid, HeroLore> _loreFactory;

  private readonly IEntityRepository<Hero, Guid> _heroes;
  private readonly IEntityRepository<HeroLore, Guid> _loreRepo;

  private readonly IHeroClassRepository _classes;
  private readonly IMythologyRepository _mythologies;
  private readonly IArchetypeRepository _archetypes;
  private readonly IOriginCultureRepository _cultures;

  private readonly IEntityRepository<Skill, Guid> _skills;
  private readonly IUnitOfWork _uow;

  public HeroSeeder(
      IEntityFactory<Guid, Hero> heroFactory,
      IEntityFactory<Guid, HeroBaseStats> statsFactory,
      IEntityFactory<Guid, HeroLore> loreFactory,
      IEntityRepository<Hero, Guid> heroes,
      IEntityRepository<HeroLore, Guid> loreRepo,
      IHeroClassRepository classes,
      IMythologyRepository mythologies,
      IArchetypeRepository archetypes,
      IOriginCultureRepository cultures,
      IEntityRepository<Skill, Guid> skills,
      IUnitOfWork uow)
  {
    _heroFactory = heroFactory;
    _statsFactory = statsFactory;
    _loreFactory = loreFactory;
    _heroes = heroes;
    _loreRepo = loreRepo;
    _classes = classes;
    _mythologies = mythologies;
    _archetypes = archetypes;
    _cultures = cultures;
    _skills = skills;
    _uow = uow;
  }

  public async Task SeedAsync(CancellationToken ct)
  {
    if ((await _heroes.GetAllAsync(ct)).Any())
      return;

    const string System = "seed-system";

    var skills = await _skills.GetAllAsync(ct);
    var skillsByName = skills.ToDictionary(skill => skill.Name, StringComparer.Ordinal);

    var heroClasses = new Dictionary<string, HeroClass>(StringComparer.Ordinal)
    {
      ["Assassin"] = await _classes.GetByNameAsync("Assassin", ct)
          ?? throw new InvalidOperationException("Missing HeroClass: Assassin"),
      ["Mage"] = await _classes.GetByNameAsync("Mage", ct)
          ?? throw new InvalidOperationException("Missing HeroClass: Mage"),
      ["Ranger"] = await _classes.GetByNameAsync("Ranger", ct)
          ?? throw new InvalidOperationException("Missing HeroClass: Ranger"),
      ["Support"] = await _classes.GetByNameAsync("Support", ct)
          ?? throw new InvalidOperationException("Missing HeroClass: Support"),
      ["Tank"] = await _classes.GetByNameAsync("Tank", ct)
          ?? throw new InvalidOperationException("Missing HeroClass: Tank"),
      ["Warrior"] = await _classes.GetByNameAsync("Warrior", ct)
          ?? throw new InvalidOperationException("Missing HeroClass: Warrior"),
    };

    var mythologies = new Dictionary<string, MythologyType>(StringComparer.Ordinal)
    {
      ["Celtic"] = await _mythologies.GetByNameAsync("Celtic", ct)
          ?? throw new InvalidOperationException("Missing Mythology: Celtic"),
      ["Chinese"] = await _mythologies.GetByNameAsync("Chinese", ct)
          ?? throw new InvalidOperationException("Missing Mythology: Chinese"),
      ["Egyptian"] = await _mythologies.GetByNameAsync("Egyptian", ct)
          ?? throw new InvalidOperationException("Missing Mythology: Egyptian"),
      ["Greek"] = await _mythologies.GetByNameAsync("Greek", ct)
          ?? throw new InvalidOperationException("Missing Mythology: Greek"),
      ["Hindu"] = await _mythologies.GetByNameAsync("Hindu", ct)
          ?? throw new InvalidOperationException("Missing Mythology: Hindu"),
      ["Japanese"] = await _mythologies.GetByNameAsync("Japanese", ct)
          ?? throw new InvalidOperationException("Missing Mythology: Japanese"),
      ["Maya"] = await _mythologies.GetByNameAsync("Maya", ct)
          ?? throw new InvalidOperationException("Missing Mythology: Maya"),
      ["Mesopotamian"] = await _mythologies.GetByNameAsync("Mesopotamian", ct)
          ?? throw new InvalidOperationException("Missing Mythology: Mesopotamian"),
      ["Norse"] = await _mythologies.GetByNameAsync("Norse", ct)
          ?? throw new InvalidOperationException("Missing Mythology: Norse"),
      ["Yoruba"] = await _mythologies.GetByNameAsync("Yoruba", ct)
          ?? throw new InvalidOperationException("Missing Mythology: Yoruba"),
    };

    var archetypes = new Dictionary<string, OriginArchetype>(StringComparer.Ordinal)
    {
      ["Demigod"] = await _archetypes.GetByNameAsync("Demigod", ct)
          ?? throw new InvalidOperationException("Missing Archetype: Demigod"),
      ["Divine"] = await _archetypes.GetByNameAsync("Divine", ct)
          ?? throw new InvalidOperationException("Missing Archetype: Divine"),
      ["Hybrid"] = await _archetypes.GetByNameAsync("Hybrid", ct)
          ?? throw new InvalidOperationException("Missing Archetype: Hybrid"),
    };

    var cultures = new Dictionary<string, OriginCulture>(StringComparer.Ordinal)
    {
      ["Africa"] = await _cultures.GetByNameAsync("Africa", ct)
          ?? throw new InvalidOperationException("Missing Culture: Africa"),
      ["Americas"] = await _cultures.GetByNameAsync("Americas", ct)
          ?? throw new InvalidOperationException("Missing Culture: Americas"),
      ["Asia"] = await _cultures.GetByNameAsync("Asia", ct)
          ?? throw new InvalidOperationException("Missing Culture: Asia"),
      ["Europe"] = await _cultures.GetByNameAsync("Europe", ct)
          ?? throw new InvalidOperationException("Missing Culture: Europe"),
      ["Mediterranean"] = await _cultures.GetByNameAsync("Mediterranean", ct)
          ?? throw new InvalidOperationException("Missing Culture: Mediterranean"),
    };

    foreach (var definition in HeroSeedCatalog.All)
    {
      var hero = _heroFactory.Create();
      var stats = _statsFactory.Create();
      var baseStats = definition.BaseStats;
      var skillKit = definition.SkillKit;
      var loreDefinition = definition.Lore;

      stats.Define(
          hero.Id,
          baseStats.BaseHealth,
          baseStats.BaseMana,
          baseStats.BaseAttackDamage,
          baseStats.BaseMagicDamage,
          baseStats.BaseIgnoreEnemyDefense,
          baseStats.BaseAttackSpeed,
          baseStats.BaseCastSpeed,
          baseStats.BaseCritChance,
          baseStats.BaseCritDamageMultiplier,
          baseStats.BaseArmor,
          baseStats.BaseMagicResistance,
          baseStats.BaseDamageReduction,
          baseStats.BaseShieldStrengthMultiplier,
          baseStats.BaseMovementSpeed,
          baseStats.BaseAttackRange,
          baseStats.BaseCooldownReduction,
          baseStats.BaseResourceRegeneration,
          System);

      hero.Define(
          definition.Name,
          GetRequired(heroClasses, definition.HeroClass, "HeroClass").Id,
          new HeroAffiliation(
              GetRequired(archetypes, definition.Archetype, "Archetype").Id,
              GetRequired(mythologies, definition.Mythology, "Mythology").Id,
              GetRequired(cultures, definition.Culture, "Culture").Id),
          stats,
          System);

      hero.SetSkillKit(new HeroSkillKit(
          GetRequired(skillsByName, skillKit.PassiveSkillName, "Skill").Id,
          GetRequired(skillsByName, skillKit.PrimarySkillName, "Skill").Id,
          GetRequired(skillsByName, skillKit.SecondarySkillName, "Skill").Id,
          GetRequired(skillsByName, skillKit.TertiarySkillName, "Skill").Id,
          GetRequired(skillsByName, skillKit.UltimateSkillName, "Skill").Id));

      var lore = CreateLore(
          hero.Id,
          loreDefinition.Title,
          loreDefinition.Description,
          loreDefinition.Background,
          System);

      await PersistHero(hero, lore, ct);
    }

    await _uow.CommitAsync(ct);
  }

  private static T GetRequired<T>(
      IReadOnlyDictionary<string, T> values,
      string name,
      string category)
  {
    if (values.TryGetValue(name, out var value))
      return value;

    throw new InvalidOperationException($"Missing {category}: {name}");
  }

  private async Task PersistHero(Hero hero, HeroLore lore, CancellationToken ct)
  {
    await _heroes.AddAsync(hero, ct);
    await _loreRepo.AddAsync(lore, ct);
  }

  private HeroLore CreateLore(Guid heroId, string title, string description, string background, string System)
  {
    var lore = _loreFactory.Create();
    lore.Define(heroId, title, description, background, System);
    return lore;
  }
}