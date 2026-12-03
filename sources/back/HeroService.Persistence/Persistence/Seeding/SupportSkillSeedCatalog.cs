using HeroService.Domain.Heroes.Skills;

namespace HeroService.Persistence.Seeding;

/// <summary>
/// Source-controlled skill definitions for the support hero group.
/// The catalogue preserves the original codex values and skill order.
/// </summary>
internal static class SupportSkillSeedCatalog
{
  internal static async Task SeedAsync(SkillSeeder seeder, CancellationToken ct, string System)
  {
    // =====================================================
    // FREYJA (SUPPORT)
    // =====================================================

    await seeder.CreateAsync(ct, System,
        name: "Vanir's Favor",
        type: SkillType.Shield,
        description: "Freyja's heals also grant a light shield to the target.",
        visualExplanation: "No aim.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: null,
            ManaCost: null,
            Damage: null,
            Healing: null,
            Shield: 60f,
            CastTime: null,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 3.5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Shield, 60f, 3f, 0f, TargetType.Ally, StackType.RefreshDuration, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Valkyries' Blessing",
        type: SkillType.Buff,
        description: "Strengthens a targeted ally, increasing their damage briefly.",
        visualExplanation: "Ally.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 7f,
            ManaCost: 55f,
            Damage: null,
            Healing: null,
            Shield: null,
            CastTime: 0.4f,
            ChannelDuration: 3f,
            CrowdControlDuration: null,
            Range: 5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Buff, 15f, 3f, 0f, TargetType.Ally, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: BuffType.AttackDamage, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Falcon Flight",
        type: SkillType.Mobility,
        description: "Dons her feathered cloak and streaks toward a direction.",
        visualExplanation: "Movement.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 12f,
            ManaCost: 60f,
            Damage: null,
            Healing: null,
            Shield: null,
            CastTime: 0.2f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Mobility, 0f, 0f, 0f, TargetType.Self, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Golden Shards",
        type: SkillType.Damage,
        description: "Throws shards of warm light.",
        visualExplanation: "Auto-target.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: null,
            ManaCost: null,
            Damage: 60f,
            Healing: null,
            Shield: null,
            CastTime: null,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 5.0f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 60f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: null, mdRatio: 0.5f, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Dawn of Folkvangr",
        type: SkillType.Ultimate,
        description: "Heals allies in an area and slows enemies present.",
        visualExplanation: "Zone.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 80f,
            ManaCost: 120f,
            Damage: null,
            Healing: 320f,
            Shield: null,
            CastTime: 0.6f,
            ChannelDuration: null,
            CrowdControlDuration: 1.5f,
            Range: 6f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Heal, 320f, 0f, 6f, TargetType.AreaAllies, StackType.None, 1, adRatio: null, mdRatio: 1.4f, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Slow, 30f, 1.5f, 6f, TargetType.AreaEnemies, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
        });


    // =====================================================
    // ISIS (SUPPORT)
    // =====================================================

    await seeder.CreateAsync(ct, System,
        name: "Ancestral Magic",
        type: SkillType.Buff,
        description: "Isis's spells slightly reduce their own cooldown when they hit an ally.",
        visualExplanation: "No aim.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: null,
            ManaCost: null,
            Damage: null,
            Healing: null,
            Shield: null,
            CastTime: null,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 3.5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Buff, 0f, 0f, 0f, TargetType.Self, StackType.Additive, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: BuffType.CooldownReduction, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Healing Wing",
        type: SkillType.Heal,
        description: "Spreads a wing that heals a targeted ally.",
        visualExplanation: "Ally.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 7f,
            ManaCost: 55f,
            Damage: null,
            Healing: 180f,
            Shield: null,
            CastTime: 0.4f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Heal, 180f, 0f, 0f, TargetType.Ally, StackType.None, 1, adRatio: null, mdRatio: 0.8f, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Veil of Isis",
        type: SkillType.Mobility,
        description: "Wraps herself in a veil and moves, protected by a shield.",
        visualExplanation: "Movement.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 12f,
            ManaCost: 60f,
            Damage: null,
            Healing: null,
            Shield: 150f,
            CastTime: 0.2f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Mobility, 0f, 0f, 0f, TargetType.Self, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Shield, 150f, 0f, 0f, TargetType.Self, StackType.None, 1, adRatio: null, mdRatio: 0.6f, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Breath of Life",
        type: SkillType.Damage,
        description: "Sends an offensive curative breeze.",
        visualExplanation: "Auto-target.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: null,
            ManaCost: null,
            Damage: 60f,
            Healing: null,
            Shield: null,
            CastTime: null,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 5.0f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 60f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: null, mdRatio: 0.5f, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Osiris's Resurrection",
        type: SkillType.Ultimate,
        description: "Marks an ally: if they fall within the next few seconds, they are reborn with part of their health.",
        visualExplanation: "Ally.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 115f,
            ManaCost: 130f,
            Damage: null,
            Healing: 320f,
            Shield: null,
            CastTime: 0.6f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.HealOverTime, 320f, 4f, 0f, TargetType.Ally, StackType.Refresh, 1, adRatio: null, mdRatio: 1.3f, hpRatio: null, isPeriodic: true, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Buff, 0f, 8f, 0f, TargetType.Ally, StackType.Refresh, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: BuffType.MaxHealth, debuffType: null),
        });


    // =====================================================
    // APHRODITE (SUPPORT)
    // =====================================================

    await seeder.CreateAsync(ct, System,
        name: "Grace",
        type: SkillType.Heal,
        description: "Aphrodite and the ally she is bonded to slowly regenerate health.",
        visualExplanation: "No aim.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: null,
            ManaCost: null,
            Damage: null,
            Healing: 40f,
            Shield: null,
            CastTime: null,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 3.5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.HealOverTime, 40f, 3f, 0f, TargetType.Self, StackType.RefreshDuration, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: true, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Embrace",
        type: SkillType.Heal,
        description: "Bonds to a targeted ally: while the bond holds, she heals them from a distance.",
        visualExplanation: "Ally.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 7f,
            ManaCost: 55f,
            Damage: null,
            Healing: 180f,
            Shield: null,
            CastTime: 0.4f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Heal, 180f, 0f, 0f, TargetType.Ally, StackType.None, 1, adRatio: null, mdRatio: 0.8f, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Buff, 0f, 4f, 0f, TargetType.Ally, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: BuffType.AttackDamage, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Flight of Doves",
        type: SkillType.Mobility,
        description: "Rises on a flight of doves toward a direction.",
        visualExplanation: "Movement.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 12f,
            ManaCost: 60f,
            Damage: null,
            Healing: null,
            Shield: null,
            CastTime: 0.2f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Mobility, 0f, 0f, 0f, TargetType.Self, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Ardent Kisses",
        type: SkillType.Damage,
        description: "Sends darts of passion.",
        visualExplanation: "Auto-target.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: null,
            ManaCost: null,
            Damage: 60f,
            Healing: null,
            Shield: null,
            CastTime: null,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 5.0f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 60f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: null, mdRatio: 0.5f, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Intoxicating Charm",
        type: SkillType.Ultimate,
        description: "Enthralls enemies in a cone, charming them toward her briefly.",
        visualExplanation: "Cone.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 80f,
            ManaCost: 120f,
            Damage: null,
            Healing: null,
            Shield: null,
            CastTime: 0.6f,
            ChannelDuration: null,
            CrowdControlDuration: 1.5f,
            Range: 5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Charm, 0f, 1.5f, 5f, TargetType.AreaEnemies, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
        });


    // =====================================================
    // GUANYIN (SUPPORT)
    // =====================================================

    await seeder.CreateAsync(ct, System,
        name: "Compassion",
        type: SkillType.Buff,
        description: "Healing an ally below a health threshold amplifies the heal.",
        visualExplanation: "No aim.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: null,
            ManaCost: null,
            Damage: null,
            Healing: null,
            Shield: null,
            CastTime: null,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 3.5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Buff, 0f, 0f, 0f, TargetType.Self, StackType.Additive, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: BuffType.HealingPower, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Willow Water",
        type: SkillType.Heal,
        description: "Pours a curative stream on a targeted ally, cleansing a weakening effect.",
        visualExplanation: "Ally.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 7f,
            ManaCost: 55f,
            Damage: null,
            Healing: 180f,
            Shield: null,
            CastTime: 0.4f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Heal, 180f, 0f, 0f, TargetType.Ally, StackType.None, 1, adRatio: null, mdRatio: 0.8f, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Utility, 0f, 0f, 0f, TargetType.Ally, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Lotus Step",
        type: SkillType.Mobility,
        description: "Glides on a lotus toward a direction.",
        visualExplanation: "Movement.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 12f,
            ManaCost: 60f,
            Damage: null,
            Healing: null,
            Shield: null,
            CastTime: 0.2f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Mobility, 0f, 0f, 0f, TargetType.Self, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Jade Droplets",
        type: SkillType.Damage,
        description: "Throws drops of blessed water.",
        visualExplanation: "Auto-target.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: null,
            ManaCost: null,
            Damage: 60f,
            Healing: null,
            Shield: null,
            CastTime: null,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 5.0f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 60f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: null, mdRatio: 0.5f, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Ocean of Mercy",
        type: SkillType.Ultimate,
        description: "Rains soothing water on an area, healing allies and slowing enemies.",
        visualExplanation: "Zone.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 80f,
            ManaCost: 120f,
            Damage: null,
            Healing: 320f,
            Shield: null,
            CastTime: 0.6f,
            ChannelDuration: null,
            CrowdControlDuration: 1.5f,
            Range: 6f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Heal, 320f, 0f, 6f, TargetType.AreaAllies, StackType.None, 1, adRatio: null, mdRatio: 1.4f, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Slow, 30f, 1.5f, 6f, TargetType.AreaEnemies, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
        });


    // =====================================================
    // BRIGID (SUPPORT)
    // =====================================================

    await seeder.CreateAsync(ct, System,
        name: "Eternal Flame",
        type: SkillType.Shield,
        description: "Brigid's shields burn enemies who strike the protected ally.",
        visualExplanation: "No aim.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: null,
            ManaCost: null,
            Damage: 50f,
            Healing: null,
            Shield: 60f,
            CastTime: null,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 3.5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Shield, 60f, 3f, 0f, TargetType.Ally, StackType.RefreshDuration, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Damage, 50f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: null, mdRatio: 0.4f, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Forge Shield",
        type: SkillType.Shield,
        description: "Places a burning shield on a targeted ally.",
        visualExplanation: "Ally.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 7f,
            ManaCost: 55f,
            Damage: null,
            Healing: null,
            Shield: 200f,
            CastTime: 0.4f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Shield, 200f, 0f, 0f, TargetType.Ally, StackType.None, 1, adRatio: null, mdRatio: 0.8f, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Ember Breath",
        type: SkillType.Mobility,
        description: "Moves in a burst of sparks.",
        visualExplanation: "Movement.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 12f,
            ManaCost: 60f,
            Damage: null,
            Healing: null,
            Shield: null,
            CastTime: 0.2f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Mobility, 0f, 0f, 0f, TargetType.Self, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Sacred Embers",
        type: SkillType.Damage,
        description: "Throws sparks from the forge.",
        visualExplanation: "Auto-target.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: null,
            ManaCost: null,
            Damage: 60f,
            Healing: null,
            Shield: null,
            CastTime: null,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 5.0f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 60f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: null, mdRatio: 0.5f, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Inspiring Blaze",
        type: SkillType.Ultimate,
        description: "Sets an area ablaze: strengthens allies present and burns enemies over time.",
        visualExplanation: "Zone.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 80f,
            ManaCost: 120f,
            Damage: null,
            Healing: null,
            Shield: null,
            CastTime: 0.6f,
            ChannelDuration: 6f,
            CrowdControlDuration: null,
            Range: 6f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Buff, 20f, 6f, 6f, TargetType.AreaAllies, StackType.Refresh, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: true, isInstant: false, isChannelled: true, buffType: BuffType.AttackDamage, debuffType: null),
            SkillSeeder.Effect(EffectType.DamageOverTime, 180f, 6f, 6f, TargetType.AreaEnemies, StackType.Refresh, 1, adRatio: null, mdRatio: 0.9f, hpRatio: null, isPeriodic: true, isInstant: false, isChannelled: true, buffType: null, debuffType: null),
        });

  }
}
