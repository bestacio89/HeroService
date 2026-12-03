using HeroService.Domain.Heroes.Skills;

namespace HeroService.Persistence.Seeding;

/// <summary>
/// Source-controlled skill definitions for the ranger hero group.
/// The catalogue preserves the original codex values and skill order.
/// </summary>
internal static class RangerSkillSeedCatalog
{
  internal static async Task SeedAsync(SkillSeeder seeder, CancellationToken ct, string System)
  {
    // =====================================================
    // ARTEMIS (RANGER)
    // =====================================================

    await seeder.CreateAsync(ct, System,
        name: "Huntress's Eye",
        type: SkillType.Debuff,
        description: "Repeated shots on the same target mark it, revealing its position.",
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
            SkillSeeder.Effect(EffectType.Debuff, 0f, 3f, 0f, TargetType.Enemy, StackType.RefreshDuration, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: DebuffType.VisionReduction),
            SkillSeeder.Effect(EffectType.Vision, 0f, 3f, 0f, TargetType.Enemy, StackType.RefreshDuration, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Piercing Arrow",
        type: SkillType.Damage,
        description: "Looses a shaft that pierces enemies in a line.",
        visualExplanation: "Line.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 7f,
            ManaCost: 55f,
            Damage: 253f,
            Healing: null,
            Shield: null,
            CastTime: 0.4f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 8f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 253f, 0f, 0f, TargetType.AreaEnemies, StackType.None, 1, adRatio: 1.2f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Doe's Leap",
        type: SkillType.Mobility,
        description: "A light leap to reposition.",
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
        name: "Lunar Shots",
        type: SkillType.Damage,
        description: "Fast, precise shots at long range.",
        visualExplanation: "Auto-target.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: null,
            ManaCost: null,
            Damage: 69f,
            Healing: null,
            Shield: null,
            CastTime: null,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 6.0f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 69f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 0.65f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Arrow of the Moon",
        type: SkillType.Ultimate,
        description: "Aims at a designated target and fells it with a shot that executes if weakened.",
        visualExplanation: "Locked.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 72f,
            ManaCost: 110f,
            Damage: 460f,
            Healing: null,
            Shield: null,
            CastTime: 0.6f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 6f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Execute, 460f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 2.0f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });


    // =====================================================
    // RAMA (RANGER)
    // =====================================================

    await seeder.CreateAsync(ct, System,
        name: "Prince's Precision",
        type: SkillType.Buff,
        description: "Rama's shots on a distant target deal bonus damage.",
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
        name: "Blazing Shaft",
        type: SkillType.Damage,
        description: "Looses a fire arrow that crosses a line and burns over time.",
        visualExplanation: "Line.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 7f,
            ManaCost: 55f,
            Damage: 253f,
            Healing: null,
            Shield: null,
            CastTime: 0.4f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 8f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 253f, 0f, 0f, TargetType.AreaEnemies, StackType.None, 1, adRatio: 1.2f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.DamageOverTime, 60f, 3f, 0f, TargetType.AreaEnemies, StackType.RefreshDuration, 1, adRatio: 0.3f, mdRatio: null, hpRatio: null, isPeriodic: true, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Prince's Step",
        type: SkillType.Mobility,
        description: "Hops back lightly while still firing.",
        visualExplanation: "Movement.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 12f,
            ManaCost: 60f,
            Damage: 150f,
            Healing: null,
            Shield: null,
            CastTime: 0.2f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 5f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Mobility, 0f, 0f, 0f, TargetType.Self, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Damage, 150f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 0.7f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Arrows of Kodanda",
        type: SkillType.Damage,
        description: "Powerful shots at very long range.",
        visualExplanation: "Auto-target.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: null,
            ManaCost: null,
            Damage: 69f,
            Healing: null,
            Shield: null,
            CastTime: null,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 6.0f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 69f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 0.65f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Brahmastra",
        type: SkillType.Ultimate,
        description: "Draws his bow and releases the divine arrow, crossing the whole map in a line and executing the weak.",
        visualExplanation: "Line.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 72f,
            ManaCost: 110f,
            Damage: 460f,
            Healing: null,
            Shield: null,
            CastTime: 0.6f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 8f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 460f, 0f, 0f, TargetType.AreaEnemies, StackType.None, 1, adRatio: 2.0f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.Execute, 150f, 0f, 0f, TargetType.AreaEnemies, StackType.None, 1, adRatio: 0.6f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });


    // =====================================================
    // HOUYI (RANGER)
    // =====================================================

    await seeder.CreateAsync(ct, System,
        name: "Nine Suns",
        type: SkillType.Damage,
        description: "Every arrow builds heat which, at a threshold, ignites the target.",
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
            SkillSeeder.Effect(EffectType.DamageOverTime, 40f, 3f, 0f, TargetType.Enemy, StackType.Additive, 3, adRatio: 0.2f, mdRatio: null, hpRatio: null, isPeriodic: true, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Solar Arrow",
        type: SkillType.Damage,
        description: "Looses a piercing shaft of fire in a line.",
        visualExplanation: "Line.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 7f,
            ManaCost: 55f,
            Damage: 253f,
            Healing: null,
            Shield: null,
            CastTime: 0.4f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 8f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 253f, 0f, 0f, TargetType.AreaEnemies, StackType.None, 1, adRatio: 1.2f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Hunter's Roll",
        type: SkillType.Mobility,
        description: "A quick roll to dodge.",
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
        name: "Burning Arrows",
        type: SkillType.Damage,
        description: "Scorching shots at long range.",
        visualExplanation: "Auto-target.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: null,
            ManaCost: null,
            Damage: 69f,
            Healing: null,
            Shield: null,
            CastTime: null,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 6.0f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 69f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 0.65f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Volley of Ten Suns",
        type: SkillType.Ultimate,
        description: "Fires a rain of blazing arrows onto a targeted area.",
        visualExplanation: "Zone.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 80f,
            ManaCost: 120f,
            Damage: 460f,
            Healing: null,
            Shield: null,
            CastTime: 0.6f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 6f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 460f, 0f, 6f, TargetType.AreaEnemies, StackType.None, 1, adRatio: 2.0f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });


    // =====================================================
    // ULLR (RANGER)
    // =====================================================

    await seeder.CreateAsync(ct, System,
        name: "Winter's Favor",
        type: SkillType.Buff,
        description: "Alternating bow and blades strengthens Ullr's next form.",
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
            SkillSeeder.Effect(EffectType.Buff, 0f, 0f, 0f, TargetType.Self, StackType.Additive, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: BuffType.AttackSpeed, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Piercing Shaft",
        type: SkillType.Damage,
        description: "Looses a shaft that pierces a line of enemies.",
        visualExplanation: "Line.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 7f,
            ManaCost: 55f,
            Damage: 253f,
            Healing: null,
            Shield: null,
            CastTime: 0.4f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 8f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 253f, 0f, 0f, TargetType.AreaEnemies, StackType.None, 1, adRatio: 1.2f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Icy Glide",
        type: SkillType.Mobility,
        description: "Glides on his skis toward a direction.",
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
        name: "Yew Arrows",
        type: SkillType.Damage,
        description: "Precise shots at long range.",
        visualExplanation: "Auto-target.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: null,
            ManaCost: null,
            Damage: 69f,
            Healing: null,
            Shield: null,
            CastTime: null,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 6.0f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 69f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 0.65f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Duelist's Challenge",
        type: SkillType.Ultimate,
        description: "Draws his bow for a charged shot at very long range: high damage that ignores part of the target's resistances. A one-sided duel, not an execute on a weakened target.",
        visualExplanation: "No aim.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 75f,
            ManaCost: 110f,
            Damage: 380f,
            Healing: null,
            Shield: null,
            CastTime: 0.8f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 10f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 380f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 1.7f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });


    // =====================================================
    // NEITH (RANGER)
    // =====================================================

    await seeder.CreateAsync(ct, System,
        name: "Thread of Fate",
        type: SkillType.Debuff,
        description: "Neith's shots leave a thread on the target; striking an already-tethered target restrains it further.",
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
            SkillSeeder.Effect(EffectType.Debuff, 0f, 3f, 0f, TargetType.Enemy, StackType.Additive, 2, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: DebuffType.MovementSpeedReduction),
        });

    await seeder.CreateAsync(ct, System,
        name: "Hunting Shaft",
        type: SkillType.Damage,
        description: "Looses a piercing arrow in a line.",
        visualExplanation: "Line.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 7f,
            ManaCost: 55f,
            Damage: 253f,
            Healing: null,
            Shield: null,
            CastTime: 0.4f,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 8f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 253f, 0f, 0f, TargetType.AreaEnemies, StackType.None, 1, adRatio: 1.2f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Weaver's Step",
        type: SkillType.Mobility,
        description: "Retreats while weaving a thread that slows pursuers.",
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
            SkillSeeder.Effect(EffectType.Slow, 30f, 1f, 4f, TargetType.AreaEnemies, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Woven Arrows",
        type: SkillType.Damage,
        description: "Long-range shots fletched with thread.",
        visualExplanation: "Auto-target.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: null,
            ManaCost: null,
            Damage: 69f,
            Healing: null,
            Shield: null,
            CastTime: null,
            ChannelDuration: null,
            CrowdControlDuration: null,
            Range: 6.0f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Damage, 69f, 0f, 0f, TargetType.Enemy, StackType.None, 1, adRatio: 0.65f, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });

    await seeder.CreateAsync(ct, System,
        name: "Web of the World",
        type: SkillType.Ultimate,
        description: "Weaves a web on the ground over an area: enemies caught are rooted.",
        visualExplanation: "Zone.",
        baseStats: new SkillSeeder.BaseStatsParams(
            Cooldown: 62f,
            ManaCost: 85f,
            Damage: null,
            Healing: null,
            Shield: null,
            CastTime: 0.6f,
            ChannelDuration: null,
            CrowdControlDuration: 1.5f,
            Range: 6f),
        effects: new[]
        {
            SkillSeeder.Effect(EffectType.Root, 0f, 1.5f, 6f, TargetType.AreaEnemies, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: false, isChannelled: false, buffType: null, debuffType: null),
            SkillSeeder.Effect(EffectType.ZoneControl, 0f, 1.5f, 6f, TargetType.AreaEnemies, StackType.None, 1, adRatio: null, mdRatio: null, hpRatio: null, isPeriodic: false, isInstant: true, isChannelled: false, buffType: null, debuffType: null),
        });
  }
}
