using HeroService.Domain.Heroes.Skills;

namespace HeroService.Persistence.Seeding;

/// <summary>
/// Source-controlled skill definitions for the warrior hero group.
/// The catalogue preserves the original codex values and skill order.
/// </summary>
internal static class WarriorSkillSeedCatalog
{
  internal static async Task SeedAsync(SkillSeeder seeder, CancellationToken ct, string System)
  {
    // =====================================================
    // THOR (WARRIOR)
    // =====================================================

    await seeder.CreateAsync(ct, System,
        name: "Static Charge",
        type: SkillType.Buff,
        description: "After casting a spell, his next basic attack electrifies the target and nearby enemies.",
        visualExplanation: "No aim.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: null,
            ManaCost: null,
            Damage: 50f,
            Healing: null,
            Shield: null,
            CastTime: null,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 3.5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Buff, 0f, 4f, 0f, TargetType.Self, StackType.Refresh, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: BuffType.AttackDamage, debuffType: null),
            SkillSeeder.Effect(EffectType.Damage, 50f, 0f, 3.5f, TargetType.AreaEnemies, StackType.None, 1, adRatio: 0.4f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Thunder Strike",
        type: SkillType.Damage,
        description: "Hurls a bolt of lightning in a straight line; the first enemy struck is stunned.",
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
            SkillSeeder.Effect(EffectType.Damage, 220f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 1.1f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Stun, 0f, 1f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Hammer's Call",
        type: SkillType.Mobility,
        description: "Throws Mjolnir at a point; reactivating teleports Thor to the hammer.",
        visualExplanation: "Zone.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 12f,
            ManaCost: 60f,
            Damage: 130f,
            Healing: null,
            Shield: null,
            CastTime: 0.2f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 6f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Mobility, 0f, 0f, 0f, TargetType.Self, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Damage, 130f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 0.8f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Mjolnir Blows",
        type: SkillType.Damage,
        description: "Heavy, slow strikes; each hit crackles a spark onto the target.",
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
            SkillSeeder.Effect(EffectType.Damage, 60f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 0.6f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Asgard's Wrath",
        type: SkillType.Ultimate,
        description: "Calls lightning down on a wide area, launching enemies into the air.",
        visualExplanation: "Zone.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 88f,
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
            SkillSeeder.Effect(EffectType.Damage, 400f, 0f, 6f, TargetType.AreaEnemies, StackType.None, 1, adRatio: 1.8f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.KnockUp, 0f, 1.5f, 6f, TargetType.AreaEnemies, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
        });


    // =====================================================
    // ARES (WARRIOR)
    // =====================================================

    await seeder.CreateAsync(ct, System,
        name: "Bloodlust",
        type: SkillType.Buff,
        description: "Ares recovers part of the damage he deals as life.",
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
        name: "Blood Harvest",
        type: SkillType.Damage,
        description: "Sweeps his spear in a cone, opening wounds that bleed over time.",
        visualExplanation: "Cone.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 8f,
            ManaCost: 55f,
            Damage: 180f,
            Healing: null,
            Shield: null,
            CastTime: 0.3f,
            ChannelDuration: 3f,
            CrowdControlDuration: null,
            Range: 3.5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 180f, 0f, 3.5f, TargetType.AreaEnemies, StackType.None, 1, adRatio: 0.9f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.DamageOverTime, 90f, 3f, 3.5f, TargetType.AreaEnemies, StackType.RefreshDuration, 1, adRatio: 0.4f, mdRatio: null, hpRatio: null, isPeriodic: true, isInstant: false, isChannelled: true, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Butcher's Charge",
        type: SkillType.Mobility,
        description: "Rushes forward and knocks back the first enemy struck.",
        visualExplanation: "Movement.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 11f,
            ManaCost: 60f,
            Damage: 150f,
            Healing: null,
            Shield: null,
            CastTime: 0.2f,
            ChannelDuration: null,
            CrowdControlDuration: 0.5f,
            Range: 7f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Mobility, 0f, 0f, 0f, TargetType.Self, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Damage, 150f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 0.8f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Knockback, 0f, 0.5f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Spear Blows",
        type: SkillType.Damage,
        description: "Fast, furious strikes; a struck enemy bleeds briefly.",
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
            SkillSeeder.Effect(EffectType.Damage, 62f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 0.6f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "War's Fury",
        type: SkillType.Ultimate,
        description: "Enters a rage: increased damage and speed, briefly terrifying nearby enemies on activation.",
        visualExplanation: "No aim.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 85f,
            ManaCost: 140f,
            Damage: null,
            Healing: null,
            Shield: null,
            CastTime: 0.3f,
            ChannelDuration: 6f,
            CrowdControlDuration: 1f,
            Range: 4f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Buff, 0f, 6f, 0f, TargetType.Self, StackType.Refresh, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: BuffType.AttackDamage, debuffType: null),
            SkillSeeder.Effect(EffectType.Fear, 0f, 1f, 4f, TargetType.AreaEnemies, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
        });


    // =====================================================
    // GUAN YU (WARRIOR)
    // =====================================================

    await seeder.CreateAsync(ct, System,
        name: "Unshakeable Loyalty",
        type: SkillType.Buff,
        description: "Below a health threshold, Guan Yu gains damage reduction that grows as he weakens.",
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
            SkillSeeder.Effect(EffectType.Buff, 0f, 0f, 0f, TargetType.Self, StackType.Additive, 1, adRatio: null, mdRatio: null, hpRatio: 0.15f, isPeriodic: false, isInstant: true, isChannelled: false, buffType: BuffType.DamageReduction, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Green Dragon Blade",
        type: SkillType.Damage,
        description: "Cleaves the air in a line, slicing every enemy aligned.",
        visualExplanation: "Line.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 7f,
            ManaCost: 50f,
            Damage: 210f,
            Healing: null,
            Shield: null,
            CastTime: 0.35f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 7.5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 210f, 0f, 0f, TargetType.AreaEnemies, StackType.None, 1, adRatio: 1.0f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Red Hare Charge",
        type: SkillType.Mobility,
        description: "Rides forward and topples enemies struck.",
        visualExplanation: "Movement.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 12f,
            ManaCost: 60f,
            Damage: 140f,
            Healing: null,
            Shield: null,
            CastTime: 0.2f,
            ChannelDuration: null,
            CrowdControlDuration: 0.6f,
            Range: 7f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Mobility, 0f, 0f, 0f, TargetType.Self, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Damage, 140f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 0.7f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Knockback, 0f, 0.6f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Halberd Sweep",
        type: SkillType.Damage,
        description: "Wide, sweeping strikes hitting a short line in front of him.",
        visualExplanation: "Auto-target.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: null,
            ManaCost: null,
            Damage: 58f,
            Healing: null,
            Shield: null,
            CastTime: null,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 1.9f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 58f, 0f, 1.5f, TargetType.AreaEnemies, StackType.None, 1, adRatio: 0.55f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Oath of the Three Brothers",
        type: SkillType.Ultimate,
        description: "A devastating charge along a long line, stunning every enemy crossed.",
        visualExplanation: "Movement.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 90f,
            ManaCost: 130f,
            Damage: 360f,
            Healing: null,
            Shield: null,
            CastTime: 0.4f,
            ChannelDuration: null,
            CrowdControlDuration: 1.2f,
            Range: 9f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Mobility, 0f, 0f, 0f, TargetType.Self, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Damage, 360f, 0f, 0f, TargetType.AreaEnemies, StackType.None, 1, adRatio: 1.6f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Stun, 0f, 1.2f, 0f, TargetType.AreaEnemies, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
        });


    // =====================================================
    // OGUN (WARRIOR)
    // =====================================================

    await seeder.CreateAsync(ct, System,
        name: "Living Metal",
        type: SkillType.Debuff,
        description: "Ogun's attacks corrode the target's armor, stacking.",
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
            SkillSeeder.Effect(EffectType.Debuff, 8f, 4f, 0f, TargetType.Enemy, StackType.Additive, 4, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: DebuffType.ArmorReduction),
        });

    await seeder.CreateAsync(ct, System,
        name: "Iron Edge",
        type: SkillType.Damage,
        description: "A cone strike that leaves a burning gash over time.",
        visualExplanation: "Cone.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 8f,
            ManaCost: 55f,
            Damage: 170f,
            Healing: null,
            Shield: null,
            CastTime: 0.3f,
            ChannelDuration: 3f,
            CrowdControlDuration: null,
            Range: 3.5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 170f, 0f, 3.5f, TargetType.AreaEnemies, StackType.None, 1, adRatio: 0.85f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.DamageOverTime, 80f, 3f, 3.5f, TargetType.AreaEnemies, StackType.RefreshDuration, 1, adRatio: 0.35f, mdRatio: null, hpRatio: null, isPeriodic: true, isInstant: false, isChannelled: true, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Blacksmith's Stride",
        type: SkillType.Mobility,
        description: "Advances while striking the ground, slowing enemies in his path.",
        visualExplanation: "Movement.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 11f,
            ManaCost: 55f,
            Damage: 110f,
            Healing: null,
            Shield: null,
            CastTime: 0.2f,
            ChannelDuration: null,
            CrowdControlDuration: 1.2f,
            Range: 6f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Mobility, 0f, 0f, 0f, TargetType.Self, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Slow, 30f, 1.2f, 4f, TargetType.AreaEnemies, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Damage, 110f, 0f, 4f, TargetType.AreaEnemies, StackType.None, 1, adRatio: 0.5f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Machete Blows",
        type: SkillType.Damage,
        description: "Iron strikes that gradually wear down the enemy's guard.",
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
            SkillSeeder.Effect(EffectType.Damage, 60f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 0.6f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Forge's Wrath",
        type: SkillType.Ultimate,
        description: "Slams his weapon down: a seismic wave in an area stuns enemies.",
        visualExplanation: "Zone.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 88f,
            ManaCost: 125f,
            Damage: 380f,
            Healing: null,
            Shield: null,
            CastTime: 0.5f,
            ChannelDuration: null,
            CrowdControlDuration: 1.3f,
            Range: 6f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 380f, 0f, 6f, TargetType.AreaEnemies, StackType.None, 1, adRatio: 1.7f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Stun, 0f, 1.3f, 6f, TargetType.AreaEnemies, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
        });


    // =====================================================
    // SUSANOO (WARRIOR)
    // =====================================================

    await seeder.CreateAsync(ct, System,
        name: "Breath of Battle",
        type: SkillType.Buff,
        description: "Every third strike releases a cutting gust around him.",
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
            Range: 3f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Buff, 0f, 0f, 0f, TargetType.Self, StackType.Capped, 3, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: BuffType.AttackSpeed, debuffType: null),
            SkillSeeder.Effect(EffectType.Damage, 55f, 0f, 3f, TargetType.AreaEnemies, StackType.None, 1, adRatio: 0.5f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Gale Blade",
        type: SkillType.Damage,
        description: "Hurls a blade of wind that passes through enemies in a line.",
        visualExplanation: "Line.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 6f,
            ManaCost: 50f,
            Damage: 200f,
            Healing: null,
            Shield: null,
            CastTime: 0.25f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 7f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 200f, 0f, 0f, TargetType.AreaEnemies, StackType.None, 1, adRatio: 0.95f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Typhoon Step",
        type: SkillType.Mobility,
        description: "A cutting dash that wounds enemies crossed.",
        visualExplanation: "Movement.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 9f,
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
            SkillSeeder.Effect(EffectType.Damage, 150f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 0.75f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Kusanagi Strikes",
        type: SkillType.Damage,
        description: "Swift strikes in pairs; the wind hisses with every pass.",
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
            Range: 1.9f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 60f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 0.6f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Orochi",
        type: SkillType.Ultimate,
        description: "Summons the eight-headed serpent, which strikes nearby enemies for several seconds.",
        visualExplanation: "No aim.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 85f,
            ManaCost: 130f,
            Damage: 340f,
            Healing: null,
            Shield: null,
            CastTime: 0.5f,
            ChannelDuration: 4f,
            CrowdControlDuration: null,
            Range: 5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Summon, 0f, 4f, 5f, TargetType.Self, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: true, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Damage, 340f, 4f, 5f, TargetType.AreaEnemies, StackType.Refresh, 1, adRatio: 1.5f, mdRatio: null, hpRatio: null, isPeriodic: true, isInstant: false, isChannelled: true, buffType: null, debuffType: null),
        });

  }
}
