using Franz.Common.Business.Domain.Factories;
using Franz.Common.Business.Repositories;
using Franz.Common.Mediator.Pipelines.Core;
using HeroService.Domain.Heroes.Skills;
using HeroService.Persistence.Persistence.Seeding;

namespace HeroService.Persistence.Seeding;

/// <summary>
/// Seeds the full 30-hero Skill roster (5 skills per Hero: Passive, Primary,
/// Secondary, Tertiary, Ultimate), translated and mapped from
/// "codex_heros_v17" (Mickael's revised codex, 5 heroes per class).
///
/// NOTE: the codex's 5 kit slots are "Attaque de base / Passive / Primary /
/// Secondary / Ultimate" -- no slot is literally named "Tertiary". Since the
/// domain's HeroSkillKit needs exactly 5 named slots and "Attaque de base"
/// is the one left over, it is mapped to TertiarySkillId here. Worth realigning
/// naming with Mickael for the next revision, not blocking on it now.
///
/// EffectType tags are taken directly from the codex -- all 25 distinct tags
/// used verified as real EffectType enum members (no generic categories this
/// time). AD/MD ratios are not given by the codex; assigned per hero's
/// dominant stat (AD-dominant vs MD-dominant/mixed), scaled by slot.
/// </summary>
public sealed class SkillSeeder : ISeeder
{
  public int Order => 3;

  private readonly IEntityFactory<Guid, Skill> _skillFactory;
  private readonly IEntityFactory<Guid, SkillEffect> _effectFactory;
  private readonly IEntityFactory<Guid, SkillLore> _loreFactory;
  private readonly IEntityFactory<Guid, SkillBaseStats> _statsFactory;

  private readonly IEntityRepository<Skill, Guid> _skills;
  private readonly IEntityRepository<SkillEffect, Guid> _effects;
  private readonly IEntityRepository<SkillLore, Guid> _lore;
  private readonly IEntityRepository<SkillBaseStats, Guid> _stats;

  private readonly IUnitOfWork _unitOfWork;

  public SkillSeeder(
      IEntityFactory<Guid, Skill> skillFactory,
      IEntityFactory<Guid, SkillEffect> effectFactory,
      IEntityFactory<Guid, SkillLore> loreFactory,
      IEntityFactory<Guid, SkillBaseStats> statsFactory,
      IEntityRepository<Skill, Guid> skills,
      IEntityRepository<SkillEffect, Guid> effects,
      IEntityRepository<SkillLore, Guid> lore,
      IEntityRepository<SkillBaseStats, Guid> stats,
      IUnitOfWork unitOfWork)
  {
    _skillFactory = skillFactory;
    _effectFactory = effectFactory;
    _loreFactory = loreFactory;
    _statsFactory = statsFactory;

    _skills = skills;
    _effects = effects;
    _lore = lore;
    _stats = stats;

    _unitOfWork = unitOfWork;
  }

  public async Task SeedAsync(CancellationToken ct)
  {
    if ((await _skills.GetAllAsync(ct)).Any())
      return;

    const string System = "seed-system";

    foreach (var group in SeedGroups)
      await group.SeedAsync(this, ct, System);

    await _unitOfWork.CommitAsync(ct);
  }

  private static readonly IReadOnlyList<SkillSeedGroup> SeedGroups =
      Array.AsReadOnly<SkillSeedGroup>(
      [
      new("Warrior", WarriorSkillSeedCatalog.SeedAsync),
      new("Assassin", AssassinSkillSeedCatalog.SeedAsync),
      new("Mage", MageSkillSeedCatalog.SeedAsync),
      new("Tank", TankSkillSeedCatalog.SeedAsync),
      new("Support", SupportSkillSeedCatalog.SeedAsync),
      new("Ranger", RangerSkillSeedCatalog.SeedAsync),
      ]);

  internal static IReadOnlyList<string> SeedGroupOrder { get; } =
      Array.AsReadOnly(SeedGroups.Select(group => group.ClassName).ToArray());

  private sealed record SkillSeedGroup(
      string ClassName,
      Func<SkillSeeder, CancellationToken, string, Task> SeedAsync);

  // =========================================================
  // CREATE CORE
  // =========================================================

  internal async Task CreateAsync(
      CancellationToken ct,
      string System,
      string name,
      SkillType type,
      string description,
      string visualExplanation,
      EffectParams[] effects,
      BaseStatsParams baseStats)
  {
    var skill = _skillFactory.Create();
    skill.Define(name, type, System);

    var stats = _statsFactory.Create();

    stats.Define(
        skill.Id,
        baseStats.Cooldown,
        baseStats.ManaCost,
        baseStats.Damage,
        baseStats.Healing,
        baseStats.Shield,
        baseStats.CastTime,
        baseStats.ChannelDuration,
        baseStats.CrowdControlDuration,
        baseStats.Range,
        System);

    skill.SetBaseStats(stats);

    await _skills.AddAsync(skill, ct);

    foreach (var p in effects)
    {
      var effect = _effectFactory.Create();

      effect.Define(
          skill.Id,
          p.EffectType,
          p.Magnitude,
          p.Duration,
          p.Radius,
          p.TargetType,
          p.StackType,
          p.MaxStacks,
          p.AdRatio,
          p.MdRatio,
          p.HpRatio,
          p.IsPeriodic,
          p.IsInstant,
          p.IsChannelled,
          p.BuffType,
          p.DebuffType,
          System);

      skill.AddEffect(effect);
      await _effects.AddAsync(effect, ct);
    }

    var lore = _loreFactory.Create();
    lore.Define(skill.Id, description, visualExplanation, System);
    await _lore.AddAsync(lore, ct);
  }

  // =========================================================
  // PARAM RECORDS + HELPERS
  // =========================================================

  internal readonly record struct EffectParams(
      EffectType EffectType,
      float Magnitude,
      float Duration,
      float Radius,
      TargetType TargetType,
      StackType StackType,
      int MaxStacks,
      float? AdRatio,
      float? MdRatio,
      float? HpRatio,
      bool IsPeriodic,
      bool IsInstant,
      bool IsChannelled,
      BuffType? BuffType,
      DebuffType? DebuffType);

  internal static EffectParams Effect(
      EffectType effectType,
      float magnitude,
      float duration,
      float radius,
      TargetType target,
      StackType stack,
      int maxStacks = 1,
      float? adRatio = null,
      float? mdRatio = null,
      float? hpRatio = null,
      bool isPeriodic = false,
      bool isInstant = true,
      bool isChannelled = false,
      BuffType? buffType = null,
      DebuffType? debuffType = null)
      => new(effectType, magnitude, duration, radius,
             target, stack, maxStacks,
             adRatio, mdRatio, hpRatio,
             isPeriodic, isInstant, isChannelled,
             buffType, debuffType);

  internal readonly record struct BaseStatsParams(
      float? Cooldown,
      float? ManaCost,
      float? Damage,
      float? Healing,
      float? Shield,
      float? CastTime,
      float? ChannelDuration,
      float? CrowdControlDuration,
      float? Range);
}