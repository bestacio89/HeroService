using Franz.Common.Business.Domain.Factories;
using Franz.Common.Business.Repositories;
using Franz.Common.Mediator.Pipelines.Core;
using HeroService.Contracts.Persistence.Heroes;
using HeroService.Domain.Heroes.Progression;
using HeroService.Persistence.Persistence.Seeding;

namespace HeroService.Persistence.Seeding;

/// <summary>
/// Seeds the identity-scoped per-level growth curves for the complete hero roster.
/// </summary>
public sealed class HeroProgressionSeeder : ISeeder
{
  private const string SeedSystem = "seed-system";

  private readonly IEntityFactory<Guid, HeroProgressionModifiers> _factory;
  private readonly IEntityRepository<HeroProgressionModifiers, Guid> _repo;
  private readonly IHeroRepository _heroes;
  private readonly IUnitOfWork _uow;

  public int Order => 8;

  public HeroProgressionSeeder(
      IEntityFactory<Guid, HeroProgressionModifiers> factory,
      IEntityRepository<HeroProgressionModifiers, Guid> repo,
      IHeroRepository heroes,
      IUnitOfWork uow)
  {
    _factory = factory;
    _repo = repo;
    _heroes = heroes;
    _uow = uow;
  }

  public async Task SeedAsync(CancellationToken ct)
  {
    if ((await _repo.GetAllAsync(ct)).Any())
      return;

    foreach (var definition in HeroProgressionSeedCatalog.All)
    {
      var hero = await _heroes.GetByNameAsync(definition.HeroName, ct)
          ?? throw new InvalidOperationException($"Missing Hero: {definition.HeroName}");

      var progression = _factory.Create();
      progression.Define(
          heroId: hero.Id,
          healthPerLevel: definition.HealthPerLevel,
          manaPerLevel: definition.ManaPerLevel,
          attackDamagePerLevel: definition.AttackDamagePerLevel,
          magicDamagePerLevel: definition.MagicDamagePerLevel,
          armorPerLevel: definition.ArmorPerLevel,
          magicResistancePerLevel: definition.MagicResistancePerLevel,
          attackSpeedPerLevel: definition.AttackSpeedPerLevel,
          castSpeedPerLevel: definition.CastSpeedPerLevel,
          resourceRegenerationPerLevel: definition.ResourceRegenerationPerLevel,
          createdBy: SeedSystem);

      await _repo.AddAsync(progression, ct);
    }

    await _uow.CommitAsync(ct);
  }
}
