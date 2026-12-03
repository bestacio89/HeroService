using HeroService.Domain.Heroes.Skills;

namespace HeroService.Persistence.Seeding;

/// <summary>
/// Source-controlled skill definitions for the assassin hero group.
/// The catalogue preserves the original codex values and skill order.
/// </summary>
internal static class AssassinSkillSeedCatalog
{
  internal static async Task SeedAsync(SkillSeeder seeder, CancellationToken ct, string System)
  {
    // =====================================================
    // LOKI (ASSASSIN)
    // =====================================================

    await seeder.CreateAsync(ct, System,
        name: "Deceit",
        type: SkillType.Buff,
        description: "After casting a spell, Loki briefly becomes invisible.",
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
            Range: null),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Buff, 0f, 1.5f, 0f, TargetType.Self, StackType.Refresh, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: BuffType.MovementSpeed, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Twin Blades",
        type: SkillType.Damage,
        description: "Throws two poisoned daggers in a line that sap life over time.",
        visualExplanation: "Line.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 7f,
            ManaCost: 55f,
            Damage: 230f,
            Healing: null,
            Shield: null,
            CastTime: 0.2f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 6f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 230f, 0f, 0f, TargetType.AreaEnemies, StackType.None, 1, adRatio: 1.1f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.DamageOverTime, 60f, 3f, 0f, TargetType.AreaEnemies, StackType.RefreshDuration, 1, adRatio: 0.3f, mdRatio: null, hpRatio: null, isPeriodic: true, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Shadow Flee",
        type: SkillType.Mobility,
        description: "Teleports away, leaving a decoy in his place.",
        visualExplanation: "Movement.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 12f,
            ManaCost: 60f,
            Damage: null,
            Healing: null,
            Shield: null,
            CastTime: 0.1f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 6.5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Mobility, 0f, 0f, 0f, TargetType.Self, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Sneaking Daggers",
        type: SkillType.Damage,
        description: "Quick strikes; a hit to the back deals bonus damage.",
        visualExplanation: "Auto-target.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: null,
            ManaCost: null,
            Damage: 64f,
            Healing: null,
            Shield: null,
            CastTime: null,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 1.8f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 64f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 0.65f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Trickster's Verdict",
        type: SkillType.Ultimate,
        description: "Teleports behind a designated target and delivers an execution strike amplified by their missing health.",
        visualExplanation: "Locked.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 80f,
            ManaCost: 120f,
            Damage: 400f,
            Healing: null,
            Shield: null,
            CastTime: 0.3f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 8f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Mobility, 0f, 0f, 0f, TargetType.Self, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Execute, 400f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 1.9f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });


    // =====================================================
    // SET (ASSASSIN)
    // =====================================================

    await seeder.CreateAsync(ct, System,
        name: "Desert's Blood",
        type: SkillType.Debuff,
        description: "Set's damage leaves a poison that lingers over time.",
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
            Range: null),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.DamageOverTime, 30f, 3f, 0f, TargetType.Enemy, StackType.RefreshDuration, 1, adRatio: 0.2f, mdRatio: null, hpRatio: null, isPeriodic: true, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Sandstorm",
        type: SkillType.Damage,
        description: "A cone gust that blinds enemies struck.",
        visualExplanation: "Cone.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 8f,
            ManaCost: 55f,
            Damage: 190f,
            Healing: null,
            Shield: null,
            CastTime: 0.3f,
            ChannelDuration: null,
            CrowdControlDuration: 1f,
            Range: 3.5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 190f, 0f, 3.5f, TargetType.AreaEnemies, StackType.None, 1, adRatio: 0.9f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Blind, 0f, 1f, 3.5f, TargetType.AreaEnemies, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Chaos Mist",
        type: SkillType.Mobility,
        description: "Dissolves into sand and reappears a short distance away.",
        visualExplanation: "Movement.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 11f,
            ManaCost: 55f,
            Damage: null,
            Healing: null,
            Shield: null,
            CastTime: 0.1f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 6f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Mobility, 0f, 0f, 0f, TargetType.Self, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Khopesh Blows",
        type: SkillType.Damage,
        description: "Strikes charged with abrasive sand.",
        visualExplanation: "Auto-target.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: null,
            ManaCost: null,
            Damage: 62f,
            Healing: null,
            Shield: null,
            CastTime: null,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 1.9f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 62f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 0.62f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Set's Judgment",
        type: SkillType.Ultimate,
        description: "Descends on a designated target and executes it, harder the more wounded they are.",
        visualExplanation: "Locked.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 78f,
            ManaCost: 120f,
            Damage: null,
            Healing: null,
            Shield: null,
            CastTime: 0.3f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 7f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Execute, 380f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 1.8f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });


    // =====================================================
    // KALI (ASSASSIN)
    // =====================================================

    await seeder.CreateAsync(ct, System,
        name: "Blood Rapture",
        type: SkillType.Buff,
        description: "Every takedown briefly increases her attack speed.",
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
            Range: null),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Buff, 0f, 5f, 0f, TargetType.Self, StackType.Refresh, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: BuffType.AttackSpeed, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Dance of Blades",
        type: SkillType.Damage,
        description: "Whirls in place, slashing every enemy around her; while whirling, she takes 25% less damage.",
        visualExplanation: "No aim.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 8f,
            ManaCost: 55f,
            Damage: 200f,
            Healing: null,
            Shield: null,
            CastTime: 0.3f,
            ChannelDuration: 1.5f,
            CrowdControlDuration: null,
            Range: 3f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 200f, 1.5f, 3f, TargetType.AreaEnemies, StackType.Refresh, 1, adRatio: 1.0f, mdRatio: null, hpRatio: null, isPeriodic: true, isInstant: false, isChannelled: true, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Buff, 25f, 1.5f, 0f, TargetType.Self, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: true, buffType: BuffType.DamageReduction, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Goddess's Leap",
        type: SkillType.Mobility,
        description: "Leaps to a targeted area, striking on landing.",
        visualExplanation: "Zone.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 10f,
            ManaCost: 55f,
            Damage: 160f,
            Healing: null,
            Shield: null,
            CastTime: 0.15f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 5.5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Mobility, 0f, 0f, 0f, TargetType.Self, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Damage, 160f, 0f, 3f, TargetType.AreaEnemies, StackType.None, 1, adRatio: 0.8f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Many Blades",
        type: SkillType.Damage,
        description: "Her many arms strike in a cascade.",
        visualExplanation: "Auto-target.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: null,
            ManaCost: null,
            Damage: 63f,
            Healing: null,
            Shield: null,
            CastTime: null,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 1.8f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 63f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 0.63f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Destructive Fury",
        type: SkillType.Ultimate,
        description: "Locks onto a target and delivers a flurry of blows that finishes it off if weakened.",
        visualExplanation: "Locked.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 75f,
            ManaCost: 120f,
            Damage: 370f,
            Healing: null,
            Shield: null,
            CastTime: 0.4f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 7f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 370f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 1.7f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Execute, 120f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 0.5f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });


    // =====================================================
    // CAMAZOTZ (ASSASSIN)
    // =====================================================

    await seeder.CreateAsync(ct, System,
        name: "Nocturnal Flight",
        type: SkillType.Buff,
        description: "Camazotz recovers 22% of damage dealt as health — a hunter of attrition, not a burst reset.",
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
            Range: null),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Buff, 0f, 0f, 0f, TargetType.Self, StackType.Additive, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: BuffType.Lifesteal, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Blood Swarm",
        type: SkillType.Damage,
        description: "Sends a swarm of bats through enemies in a line.",
        visualExplanation: "Line.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 7f,
            ManaCost: 55f,
            Damage: 210f,
            Healing: null,
            Shield: null,
            CastTime: 0.2f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 6.5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 210f, 0f, 0f, TargetType.AreaEnemies, StackType.None, 1, adRatio: 1.0f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Raptor Dive",
        type: SkillType.Mobility,
        description: "Takes flight and dives on a targeted point.",
        visualExplanation: "Zone.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 11f,
            ManaCost: 55f,
            Damage: 150f,
            Healing: null,
            Shield: null,
            CastTime: 0.15f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 6f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Mobility, 0f, 0f, 0f, TargetType.Self, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Damage, 150f, 0f, 3f, TargetType.AreaEnemies, StackType.None, 1, adRatio: 0.75f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Claws and Fangs",
        type: SkillType.Damage,
        description: "Quick lacerations followed by a bite.",
        visualExplanation: "Auto-target.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: null,
            ManaCost: null,
            Damage: 61f,
            Healing: null,
            Shield: null,
            CastTime: null,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 1.8f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 61f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 0.61f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Feast of Xibalba",
        type: SkillType.Ultimate,
        description: "Locks onto a weakened target, drains it, and heals as it executes.",
        visualExplanation: "Locked.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 78f,
            ManaCost: 120f,
            Damage: null,
            Healing: 150f,
            Shield: null,
            CastTime: 0.3f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 7f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Execute, 380f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 1.8f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Heal, 150f, 0f, 0f, TargetType.Self, StackType.None, 1, adRatio: 0.6f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });


    // =====================================================
    // NYX (ASSASSIN)
    // =====================================================

    await seeder.CreateAsync(ct, System,
        name: "Nightfall Veil",
        type: SkillType.Buff,
        description: "In darkness, Nyx gains speed and expanded vision.",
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
            Range: null),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Buff, 0f, 0f, 0f, TargetType.Self, StackType.Additive, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: BuffType.MovementSpeed, debuffType: null),
            SkillSeeder.Effect(EffectType.Vision, 0f, 0f, 4f, TargetType.Self, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Blade of Darkness",
        type: SkillType.Damage,
        description: "Throws a blade of shadow that streaks in a straight line.",
        visualExplanation: "Line.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 7f,
            ManaCost: 55f,
            Damage: 220f,
            Healing: null,
            Shield: null,
            CastTime: 0.2f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 6.5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 220f, 0f, 0f, TargetType.AreaEnemies, StackType.None, 1, adRatio: 1.05f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Shadow Step",
        type: SkillType.Mobility,
        description: "Melts into darkness and resurfaces elsewhere.",
        visualExplanation: "Movement.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 9f,
            ManaCost: 50f,
            Damage: null,
            Healing: null,
            Shield: null,
            CastTime: 0.1f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 6f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Mobility, 0f, 0f, 0f, TargetType.Self, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Shadow Blades",
        type: SkillType.Damage,
        description: "Silent strikes that seem to leap from the dark.",
        visualExplanation: "Auto-target.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: null,
            ManaCost: null,
            Damage: 62f,
            Healing: null,
            Shield: null,
            CastTime: null,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 1.8f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 62f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 0.62f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Everlasting Night",
        type: SkillType.Ultimate,
        description: "Plunges an area into absolute darkness, blinding enemies caught inside.",
        visualExplanation: "Zone.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 82f,
            ManaCost: 125f,
            Damage: null,
            Healing: null,
            Shield: null,
            CastTime: 0.4f,
            ChannelDuration: 4f,
            CrowdControlDuration: null,
            Range: 6f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Blind, 0f, 4f, 6f, TargetType.AreaEnemies, StackType.Refresh, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: false, isChannelled: true, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.ZoneControl, 0f, 4f, 6f, TargetType.AreaEnemies, StackType.Refresh, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: true, isInstant: false, isChannelled: true, buffType: null, debuffType: null),
        });

  }
}
