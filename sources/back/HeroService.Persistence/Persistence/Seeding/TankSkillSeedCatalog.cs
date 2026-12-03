using HeroService.Domain.Heroes.Skills;

namespace HeroService.Persistence.Seeding;

/// <summary>
/// Source-controlled skill definitions for the tank hero group.
/// The catalogue preserves the original codex values and skill order.
/// </summary>
internal static class TankSkillSeedCatalog
{
  internal static async Task SeedAsync(SkillSeeder seeder, CancellationToken ct, string System)
  {
    // =====================================================
    // HERAKLES (TANK)
    // =====================================================

    await seeder.CreateAsync(ct, System,
        name: "Hero's Endurance",
        type: SkillType.Buff,
        description: "Every hit taken briefly hardens Herakles, reducing subsequent damage.",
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
            SkillSeeder.Effect(EffectType.Buff, 0f, 2f, 0f, TargetType.Self, StackType.RefreshDuration, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: BuffType.DamageReduction, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Nemean Grip",
        type: SkillType.Control,
        description: "Throws his grip in a straight line: the first enemy struck is pulled to him.",
        visualExplanation: "Line.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 7f,
            ManaCost: 55f,
            Damage: 220f,
            Healing: null,
            Shield: null,
            CastTime: 0.4f,
            ChannelDuration: null,
            CrowdControlDuration: 1f,
            Range: 8f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Pull, 0f, 1f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: 0.05f, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Damage, 220f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 0.5f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Lion's Charge",
        type: SkillType.Mobility,
        description: "Charges forward, bowling over and stunning the first enemy struck.",
        visualExplanation: "Movement.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 12f,
            ManaCost: 60f,
            Damage: 130f,
            Healing: null,
            Shield: null,
            CastTime: 0.2f,
            ChannelDuration: null,
            CrowdControlDuration: 1f,
            Range: 5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Mobility, 0f, 0f, 0f, TargetType.Self, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Stun, 0f, 1f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: 0.04f, isPeriodic: false, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Damage, 130f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 0.4f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Club Blows",
        type: SkillType.Damage,
        description: "Crushing, slow strikes.",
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
            Range: 1.8f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 60f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 0.55f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Twelve Labors",
        type: SkillType.Ultimate,
        description: "Anchors himself: for a few seconds, deals heavy area damage and resists enormously.",
        visualExplanation: "No aim.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 80f,
            ManaCost: 120f,
            Damage: 400f,
            Healing: null,
            Shield: null,
            CastTime: 0.6f,
            ChannelDuration: 4f,
            CrowdControlDuration: null,
            Range: 3.5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Buff, 0f, 4f, 0f, TargetType.Self, StackType.Refresh, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: true, buffType: BuffType.DamageReduction, debuffType: null),
            SkillSeeder.Effect(EffectType.Damage, 400f, 4f, 3.5f, TargetType.AreaEnemies, StackType.Refresh, 1, adRatio: 0.6f, mdRatio: null, hpRatio: null, isPeriodic: true, isInstant: false, isChannelled: true, buffType: null, debuffType: null),
        });


    // =====================================================
    // YMIR (TANK)
    // =====================================================

    await seeder.CreateAsync(ct, System,
        name: "Flesh of Ice",
        type: SkillType.Shield,
        description: "While standing still, Ymir regenerates a shield of frost.",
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
            SkillSeeder.Effect(EffectType.Shield, 60f, 3f, 0f, TargetType.Self, StackType.RefreshDuration, 1, adRatio: null, mdRatio: null, hpRatio: 0.02f, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Glacial Shard",
        type: SkillType.Damage,
        description: "Throws an ice spike in a line that slows the target.",
        visualExplanation: "Line.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 7f,
            ManaCost: 55f,
            Damage: 220f,
            Healing: null,
            Shield: null,
            CastTime: 0.4f,
            ChannelDuration: null,
            CrowdControlDuration: 1f,
            Range: 8f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 220f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 0.5f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Slow, 30f, 1f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Wall of Frost",
        type: SkillType.Control,
        description: "Raises a wall of ice on the ground to block passage.",
        visualExplanation: "Zone.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 12f,
            ManaCost: 60f,
            Damage: null,
            Healing: null,
            Shield: null,
            CastTime: 0.2f,
            ChannelDuration: 6f,
            CrowdControlDuration: null,
            Range: 6f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.ZoneControl, 0f, 6f, 3f, TargetType.Ground, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: true, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Frost Fists",
        type: SkillType.Damage,
        description: "Heavy blows that numb with cold.",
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
            Range: 1.8f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 60f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 0.55f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Grip of Frost",
        type: SkillType.Ultimate,
        description: "Freezes enemies in a nearby area in place for a short time.",
        visualExplanation: "No aim.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 80f,
            ManaCost: 120f,
            Damage: null,
            Healing: null,
            Shield: null,
            CastTime: 0.6f,
            ChannelDuration: null,
            CrowdControlDuration: 1.5f,
            Range: 3.5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Freeze, 0f, 1.5f, 3.5f, TargetType.AreaEnemies, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
        });


    // =====================================================
    // GEB (TANK)
    // =====================================================

    await seeder.CreateAsync(ct, System,
        name: "Stone Skin",
        type: SkillType.Buff,
        description: "Geb's telluric mass reduces the crowd control effects he suffers.",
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
            SkillSeeder.Effect(EffectType.Buff, 0f, 0f, 0f, TargetType.Self, StackType.Additive, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: BuffType.Tenacity, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Telluric Shard",
        type: SkillType.Damage,
        description: "Throws a rock in a line that stuns the first target.",
        visualExplanation: "Line.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 7f,
            ManaCost: 55f,
            Damage: 220f,
            Healing: null,
            Shield: null,
            CastTime: 0.4f,
            ChannelDuration: null,
            CrowdControlDuration: 1f,
            Range: 8f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 220f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 0.5f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Stun, 0f, 1f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Earthen Aegis",
        type: SkillType.Shield,
        description: "Wraps a targeted ally in a protective casing of stone.",
        visualExplanation: "Ally.",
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
            SkillSeeder.Effect(EffectType.Shield, 150f, 0f, 0f, TargetType.Ally, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: 0.06f, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Stone Fists",
        type: SkillType.Damage,
        description: "Massive blows of rock.",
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
            Range: 1.8f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 60f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 0.55f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Cataclysm",
        type: SkillType.Ultimate,
        description: "Shakes a wide area, launching enemies into the air.",
        visualExplanation: "Zone.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 87f,
            ManaCost: 120f,
            Damage: 400f,
            Healing: null,
            Shield: null,
            CastTime: 0.6f,
            ChannelDuration: null,
            CrowdControlDuration: 1.5f,
            Range: 6f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 400f, 0f, 6f, TargetType.AreaEnemies, StackType.None, 1, adRatio: 0.6f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.KnockUp, 0f, 1.5f, 6f, TargetType.AreaEnemies, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
        });


    // =====================================================
    // KUMBHAKARNA (TANK)
    // =====================================================

    await seeder.CreateAsync(ct, System,
        name: "Giant's Slumber",
        type: SkillType.Buff,
        description: "Standing still, Kumbhakarna builds power; his next strike is amplified.",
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
            SkillSeeder.Effect(EffectType.Buff, 0f, 0f, 0f, TargetType.Self, StackType.Additive, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: BuffType.AttackDamage, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Great Sweep",
        type: SkillType.Damage,
        description: "Sweeps a cone in front of him, knocking enemies back.",
        visualExplanation: "Cone.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 7f,
            ManaCost: 55f,
            Damage: 220f,
            Healing: null,
            Shield: null,
            CastTime: 0.4f,
            ChannelDuration: null,
            CrowdControlDuration: 1f,
            Range: 5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 220f, 0f, 3.5f, TargetType.AreaEnemies, StackType.None, 1, adRatio: 0.6f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Knockback, 0f, 1f, 3.5f, TargetType.AreaEnemies, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Ponderous Stride",
        type: SkillType.Mobility,
        description: "Advances heavily, unaffected by restraints while moving.",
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
        name: "Massive Backhand",
        type: SkillType.Damage,
        description: "Slow but devastating blows.",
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
            Range: 1.8f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 60f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 0.55f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Terrible Awakening",
        type: SkillType.Ultimate,
        description: "Wakes with a crash: stuns and puts to sleep the enemies of a wide area.",
        visualExplanation: "Zone.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 90f,
            ManaCost: 120f,
            Damage: null,
            Healing: null,
            Shield: null,
            CastTime: 0.6f,
            ChannelDuration: null,
            CrowdControlDuration: 1.5f,
            Range: 6f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Stun, 0f, 1.5f, 6f, TargetType.AreaEnemies, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Sleep, 0f, 1.5f, 6f, TargetType.AreaEnemies, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
        });


    // =====================================================
    // GILGAMESH (TANK)
    // =====================================================

    await seeder.CreateAsync(ct, System,
        name: "Two-Thirds Divine",
        type: SkillType.Buff,
        description: "Gilgamesh regenerates health when surrounded by several enemies.",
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
            SkillSeeder.Effect(EffectType.Buff, 0f, 0f, 0f, TargetType.Self, StackType.Additive, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: BuffType.Lifesteal, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Celestial Slash",
        type: SkillType.Damage,
        description: "Brings his axe down in a line, wounding enemies aligned.",
        visualExplanation: "Line.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 7f,
            ManaCost: 55f,
            Damage: 220f,
            Healing: null,
            Shield: null,
            CastTime: 0.4f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 8f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 220f, 0f, 0f, TargetType.AreaEnemies, StackType.None, 1, adRatio: 0.6f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Charge of Uruk",
        type: SkillType.Mobility,
        description: "Rushes to a point and taunts nearby enemies on arrival.",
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
            SkillSeeder.Effect(EffectType.Taunt, 0f, 1f, 3.5f, TargetType.AreaEnemies, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Royal Blows",
        type: SkillType.Damage,
        description: "Authoritative axe strikes.",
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
            Range: 1.8f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 60f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 0.55f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "King's Judgment",
        type: SkillType.Ultimate,
        description: "Challenges an area: enemies are forced to attack him and see their damage reduced.",
        visualExplanation: "No aim.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 80f,
            ManaCost: 120f,
            Damage: null,
            Healing: null,
            Shield: null,
            CastTime: 0.6f,
            ChannelDuration: null,
            CrowdControlDuration: 1.5f,
            Range: 3.5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Taunt, 0f, 1.5f, 3.5f, TargetType.AreaEnemies, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Debuff, 25f, 4f, 3.5f, TargetType.AreaEnemies, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: DebuffType.AttackDamageReduction),
        });

  }
}
