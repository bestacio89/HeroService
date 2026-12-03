using HeroService.Domain.Heroes.Skills;

namespace HeroService.Persistence.Seeding;

/// <summary>
/// Source-controlled skill definitions for the mage hero group.
/// The catalogue preserves the original codex values and skill order.
/// </summary>
internal static class MageSkillSeedCatalog
{
  internal static async Task SeedAsync(SkillSeeder seeder, CancellationToken ct, string System)
  {
    // =====================================================
    // ZEUS (MAGE)
    // =====================================================

    await seeder.CreateAsync(ct, System,
        name: "Celestial Charge",
        type: SkillType.Debuff,
        description: "Zeus's spells mark the target; at three marks, they take an extra discharge.",
        visualExplanation: "No aim.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: null,
            ManaCost: null,
            Damage: 55f,
            Healing: null,
            Shield: null,
            CastTime: null,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 3.5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Debuff, 0f, 4f, 0f, TargetType.Enemy, StackType.Additive, 3, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: DebuffType.MagicResistanceReduction),
            SkillSeeder.Effect(EffectType.Damage, 55f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: null, mdRatio: 0.5f, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Targeted Bolt",
        type: SkillType.Damage,
        description: "Calls down lightning on a chosen area.",
        visualExplanation: "Zone.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 7f,
            ManaCost: 55f,
            Damage: 242f,
            Healing: null,
            Shield: null,
            CastTime: 0.4f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 6f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 242f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: null, mdRatio: 1.1f, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Olympus Gale",
        type: SkillType.Mobility,
        description: "Knocks back nearby enemies with a backhand and steps away.",
        visualExplanation: "Movement.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 12f,
            ManaCost: 60f,
            Damage: null,
            Healing: null,
            Shield: null,
            CastTime: 0.2f,
            ChannelDuration: null,
            CrowdControlDuration: 1f,
            Range: 5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Mobility, 0f, 0f, 0f, TargetType.Self, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Knockback, 0f, 1f, 4f, TargetType.AreaEnemies, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Sparks",
        type: SkillType.Damage,
        description: "Medium-range electric discharges.",
        visualExplanation: "Auto-target.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: null,
            ManaCost: null,
            Damage: 66f,
            Healing: null,
            Shield: null,
            CastTime: null,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 5.5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 66f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: null, mdRatio: 0.6f, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Sky's Wrath",
        type: SkillType.Ultimate,
        description: "Unleashes a rain of lightning that jumps between enemies across a wide area.",
        visualExplanation: "Zone.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 80f,
            ManaCost: 120f,
            Damage: 440f,
            Healing: null,
            Shield: null,
            CastTime: 0.6f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 6f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 440f, 0f, 6f, TargetType.AreaEnemies, StackType.None, 1, adRatio: null, mdRatio: 1.6f, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });


    // =====================================================
    // RA (MAGE)
    // =====================================================

    await seeder.CreateAsync(ct, System,
        name: "Solar Fire",
        type: SkillType.Damage,
        description: "Ra's spells set the target ablaze, dealing damage over time.",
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
            SkillSeeder.Effect(EffectType.DamageOverTime, 50f, 3f, 0f, TargetType.Enemy, StackType.RefreshDuration, 1, adRatio: null, mdRatio: 0.3f, hpRatio: null, isPeriodic: true, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Solar Ray",
        type: SkillType.Damage,
        description: "Fires a long beam of fire in a straight line.",
        visualExplanation: "Line.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 7f,
            ManaCost: 55f,
            Damage: 242f,
            Healing: null,
            Shield: null,
            CastTime: 0.4f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 8f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 242f, 0f, 0f, TargetType.AreaEnemies, StackType.None, 1, adRatio: null, mdRatio: 1.05f, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Ascension",
        type: SkillType.Mobility,
        description: "Rises briefly, untouchable, and lands further away.",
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
        name: "Rays",
        type: SkillType.Damage,
        description: "Beams of burning light.",
        visualExplanation: "Auto-target.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: null,
            ManaCost: null,
            Damage: 66f,
            Healing: null,
            Shield: null,
            CastTime: null,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 5.5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 66f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: null, mdRatio: 0.6f, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Noon Judgment",
        type: SkillType.Ultimate,
        description: "Converges light on an area, burning enemies and healing allies present.",
        visualExplanation: "Zone.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 80f,
            ManaCost: 120f,
            Damage: 440f,
            Healing: 320f,
            Shield: null,
            CastTime: 0.6f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 6f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 440f, 0f, 6f, TargetType.AreaEnemies, StackType.None, 1, adRatio: null, mdRatio: 1.6f, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Heal, 320f, 0f, 6f, TargetType.AreaAllies, StackType.None, 1, adRatio: null, mdRatio: 1.1f, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });


    // =====================================================
    // AGNI (MAGE)
    // =====================================================

    await seeder.CreateAsync(ct, System,
        name: "Combustion",
        type: SkillType.Buff,
        description: "Four consecutive spells trigger an explosion on the next target struck.",
        visualExplanation: "No aim.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: null,
            ManaCost: null,
            Damage: 55f,
            Healing: null,
            Shield: null,
            CastTime: null,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 3.5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Buff, 0f, 0f, 0f, TargetType.Self, StackType.Capped, 4, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: BuffType.AbilityPower, debuffType: null),
            SkillSeeder.Effect(EffectType.Damage, 55f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: null, mdRatio: 0.5f, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Flame Javelin",
        type: SkillType.Damage,
        description: "Throws a spear of fire in a line.",
        visualExplanation: "Line.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 7f,
            ManaCost: 55f,
            Damage: 242f,
            Healing: null,
            Shield: null,
            CastTime: 0.4f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 8f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 242f, 0f, 0f, TargetType.AreaEnemies, StackType.None, 1, adRatio: null, mdRatio: 1.05f, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Blazing Trail",
        type: SkillType.Mobility,
        description: "Leaps away, leaving a trail of flame on the ground.",
        visualExplanation: "Movement.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 12f,
            ManaCost: 60f,
            Damage: null,
            Healing: null,
            Shield: null,
            CastTime: 0.2f,
            ChannelDuration: 3f,
            CrowdControlDuration: null,
            Range: 5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Mobility, 0f, 0f, 0f, TargetType.Self, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.ZoneControl, 0f, 3f, 4f, TargetType.AreaEnemies, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: true, isInstant: false, isChannelled: true, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Ember Spit",
        type: SkillType.Damage,
        description: "Throws small flames.",
        visualExplanation: "Auto-target.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: null,
            ManaCost: null,
            Damage: 66f,
            Healing: null,
            Shield: null,
            CastTime: null,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 5.5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 66f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: null, mdRatio: 0.6f, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Pillar of Fire",
        type: SkillType.Ultimate,
        description: "A column of fire erupts on an area, launching enemies into the air.",
        visualExplanation: "Zone.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 87f,
            ManaCost: 120f,
            Damage: 440f,
            Healing: null,
            Shield: null,
            CastTime: 0.6f,
            ChannelDuration: null,
            CrowdControlDuration: 1.5f,
            Range: 6f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 440f, 0f, 6f, TargetType.AreaEnemies, StackType.None, 1, adRatio: null, mdRatio: 1.6f, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.KnockUp, 0f, 1.5f, 6f, TargetType.AreaEnemies, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
        });


    // =====================================================
    // RAIJIN (MAGE)
    // =====================================================

    await seeder.CreateAsync(ct, System,
        name: "Storm's Rhythm",
        type: SkillType.Buff,
        description: "Every spell briefly accelerates the casting of the next one.",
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
            SkillSeeder.Effect(EffectType.Buff, 0f, 3f, 0f, TargetType.Self, StackType.Refresh, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: BuffType.CooldownReduction, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Thunderclap",
        type: SkillType.Damage,
        description: "Sends a shockwave in a cone in front of him.",
        visualExplanation: "Cone.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 7f,
            ManaCost: 55f,
            Damage: 242f,
            Healing: null,
            Shield: null,
            CastTime: 0.4f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 242f, 0f, 3.5f, TargetType.AreaEnemies, StackType.None, 1, adRatio: null, mdRatio: 1.05f, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Thunder Step",
        type: SkillType.Mobility,
        description: "Moves in a flash of lightning toward a direction.",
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
        name: "Drum Rolls",
        type: SkillType.Damage,
        description: "Strikes the air with his drumsticks, sending sonic waves.",
        visualExplanation: "Auto-target.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: null,
            ManaCost: null,
            Damage: 66f,
            Healing: null,
            Shield: null,
            CastTime: null,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 5.5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 66f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: null, mdRatio: 0.6f, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Drum Fury",
        type: SkillType.Ultimate,
        description: "Calls lightning onto an area, stunning enemies struck.",
        visualExplanation: "Zone.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 80f,
            ManaCost: 120f,
            Damage: 440f,
            Healing: null,
            Shield: null,
            CastTime: 0.6f,
            ChannelDuration: null,
            CrowdControlDuration: 1.5f,
            Range: 6f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 440f, 0f, 6f, TargetType.AreaEnemies, StackType.None, 1, adRatio: null, mdRatio: 1.6f, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Stun, 0f, 1.5f, 6f, TargetType.AreaEnemies, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
        });


    // =====================================================
    // MARDUK (MAGE)
    // =====================================================

    await seeder.CreateAsync(ct, System,
        name: "Tablets of Destiny",
        type: SkillType.Buff,
        description: "Marduk's spells against a restrained target deal bonus damage; he trades raw power for longer, more frequent restraints.",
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
            SkillSeeder.Effect(EffectType.Buff, 0f, 0f, 0f, TargetType.Self, StackType.Additive, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: BuffType.AbilityPower, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Net of the Winds",
        type: SkillType.Damage,
        description: "Throws a net in a line that roots the first enemy caught.",
        visualExplanation: "Line.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 6f,
            ManaCost: 55f,
            Damage: 218f,
            Healing: null,
            Shield: null,
            CastTime: 0.4f,
            ChannelDuration: null,
            CrowdControlDuration: 1.1f,
            Range: 8f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Root, 0f, 1.1f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Damage, 218f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: null, mdRatio: 1.0f, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Primordial Breath",
        type: SkillType.Mobility,
        description: "Retreats while blowing a gust that slows pursuers.",
        visualExplanation: "Movement.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 10f,
            ManaCost: 60f,
            Damage: null,
            Healing: null,
            Shield: null,
            CastTime: 0.2f,
            ChannelDuration: null,
            CrowdControlDuration: 1.1f,
            Range: 5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Mobility, 0f, 0f, 0f, TargetType.Self, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Slow, 30f, 1.1f, 4f, TargetType.AreaEnemies, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Shards of Power",
        type: SkillType.Damage,
        description: "Throws fragments of primordial energy.",
        visualExplanation: "Auto-target.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: null,
            ManaCost: null,
            Damage: 66f,
            Healing: null,
            Shield: null,
            CastTime: null,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 5.5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 66f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: null, mdRatio: 0.6f, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Seal of Tiamat",
        type: SkillType.Ultimate,
        description: "Seals an area: enemies inside are slowed and take increasing damage.",
        visualExplanation: "Zone.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 65f,
            ManaCost: 85f,
            Damage: 396f,
            Healing: null,
            Shield: null,
            CastTime: 0.6f,
            ChannelDuration: null,
            CrowdControlDuration: 1.7f,
            Range: 6f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.ZoneControl, 0f, 1.7f, 6f, TargetType.AreaEnemies, StackType.Refresh, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: true, isInstant: false, isChannelled: true, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Slow, 35f, 1.7f, 6f, TargetType.AreaEnemies, StackType.Refresh, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: true, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Damage, 396f, 1.7f, 6f, TargetType.AreaEnemies, StackType.Refresh, 1, adRatio: null, mdRatio: 1.5f, hpRatio: null, isPeriodic: true, isInstant: false, isChannelled: true, buffType: null, debuffType: null),
        });

  }
}
