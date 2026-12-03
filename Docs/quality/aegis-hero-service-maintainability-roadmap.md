# HeroService maintainability improvement roadmap

## Assessment baseline

Source report: `AegisReport_HeroService_20261203_172905.json`  
Scan date: 2026-12-03  
Aegis version: 1.5.0

- 1,204 files scanned.
- 44 reported violations.
- Project Health: 98.90.
- Maintainability Index: 98.88.
- Coverage-adjusted Health: 39.56.
- Assessment incomplete: 40/76 registered rules applicable; 26 unsupported.
- Semantic analysis has incomplete project references and compiler-input coverage. The report also records a missing TypeScript worker.

The raw violation count must not be used as a refactoring backlog. Each finding is classified below by source evidence and architectural value.

## Classification

### A. Actionable production-code improvements

| Priority | Target | Report signal | Assessment | Action |
|---|---|---|---|---|
| P1 | `HeroProgressionSeeder.cs` | Complexity estimate 32; maintainability concerns | Repeated per-hero lookup, construction, definition and persistence blocks are real duplication. The score is not a precise cyclomatic measure because the evaluator counts source patterns such as null-coalescing expressions. | Extract progression values into a declarative, immutable seed catalogue and use one shared persistence path. Preserve every hero name and numeric value. Evaluate whether the existing repository contract supports a safe single-query lookup; do not introduce cross-context coupling. |
| P2 | `HeroSeeder.cs`, `SkillSeeder.cs` | Large data-heavy seeders; complexity estimates | Large catalogue data is not automatically complex business logic. Their content/orchestration separation may be improved, but only with exact data-preservation tests. | Review separately after P1. Do not combine independent seeder rewrites. |
| P2 | `HeroClient.cs` | Complexity estimate 11 | The four optional filters are straightforward query construction. No demonstrated defect or meaningful maintenance burden yet. | Keep unless a focused test or change demonstrates a useful extraction. |
| P2 | `ReconnectModal.razor.js` | File naming violation | Blazor JS interop colocated-file naming may intentionally use this suffix. | Verify framework convention before changing. No rename based on the finding alone. |

### B. Findings that should not trigger refactoring

| Target | Why the signal is misleading | Decision |
|---|---|---|
| `SkillEffectSnapshot.cs` | Large immutable snapshot with explicit effect flags and derived aggregate query. The flat shape is intentional for snapshot consumption. | Retain shape; review behaviour only if a concrete domain defect appears. |
| `SkillEffectSnapshotDto.cs` | Contract mirror of the snapshot. Splitting it would introduce contract churn without demonstrated value. | Preserve client contract. |
| `HeroModifier.cs`, `SkillModifier.cs`, `SkillBaseStats.cs` | Mostly state assignment and validation in domain entities. Nullable numeric properties and parameter count are not meaningful branch complexity. | Do not split domain entities merely to lower a heuristic score. |
| `ApplicationDbContextModelSnapshot.cs` | EF-generated model snapshot. | Exclude generated files from maintainability refactoring and evaluator scoring. |
| Timestamped EF migration files | Their names are generated migration identity. | Exempt from generic file-name rules. |

### C. Analysis reliability work (Aegis-side, not HeroService refactoring)

The report contains diagnostics including `CSharpProjectReferenceOutputUnavailable`, `CSharpCompilationReferencesIncomplete`, and `CSharpCompilerOptionsNotFullyEvaluated`. It also reports `TypeScriptWorkerNotConfigured`.

These limitations mean semantic findings and coverage-adjusted health must be interpreted cautiously. They are not reasons to alter HeroService source. Aegis should be given verified project outputs, complete compiler inputs and a configured TypeScript worker before its coverage score is treated as representative.

## Execution plan

### Checkpoint 1 — Persistence / progression seeding

- Refactor only `HeroProgressionSeeder`.
- Move the 30 progression rows into a typed immutable catalogue local to the persistence seeding boundary.
- Keep entity creation through `IEntityFactory`, persistence through `IEntityRepository`, and the existing unit-of-work commit.
- Preserve the existing seed idempotency guard and missing-hero failure semantics.
- Do not change domain entities, persistence schema, contracts, or seeding order.
- Add integration coverage that verifies the complete roster and representative exact progression values, as well as idempotency and missing-reference behaviour.
- Run the existing GitHub Actions validation; no local test environment is required.

### Checkpoint 2 — Hero catalogue seeding

Review `HeroSeeder` independently. Only extract catalogue data if tests can prove exact preservation of hero identities, class/mythology/archetype/culture links, stats, lore and skill-slot assignments.

### Checkpoint 3 — Skill catalogue seeding

Review `SkillSeeder` independently. Preserve all skill/effect/stat/lore values and relationships. Do not turn domain data into a new runtime or persistence abstraction solely to satisfy Aegis.

### Checkpoint 4 — Reassess findings

Run Aegis against the merged code and compare:
- findings by rule and exact source location;
- evaluator evidence and method-level attribution;
- production versus generated/test source scope;
- semantic-analysis diagnostics and coverage completeness.

## Acceptance criteria

- No gameplay values, seed order, entity lifecycle or persisted schema changes.
- No new cross-service dependency or public contract.
- Seed execution remains idempotent.
- Missing required catalogue references still fail explicitly.
- Integration tests verify exact data and persistence outcomes.
- GitHub Actions is green before merge.
- Aegis improvements are accepted only when supported by better evidence, not merely a higher score.
