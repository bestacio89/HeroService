# HeroService maintainability improvement roadmap

## Assessment baseline

Initial report: `AegisReport_HeroService_20261203_172905.json`  
Follow-up report: `AegisReport_HeroService_20261203_182234.json`  
Scan date: 2026-12-03

| Metric | Initial scan | Follow-up scan |
|---|---:|---:|
| Files scanned | 1,204 | 1,210 |
| Reported violations | 44 | 43 |
| Project Health | 98.90 | 98.93 |
| Maintainability Index | 98.88 | 98.91 |
| Coverage-adjusted Health | 39.56 | 39.57 |

The meaningful first improvement was that `HeroProgressionSeeder.cs` disappeared from the follow-up findings after its catalogue extraction. The small aggregate score movements are secondary; they are not evidence of code quality by themselves.

The follow-up assessment remains incomplete:

- 76 registered rules.
- 40 applicable rules; 26 unsupported.
- 16 rules evaluated; 5 violated.
- Rule evaluation coverage: 40%.
- Rule capability coverage: 65.79%.
- 11,396 diagnostics, including 55 unavailable C# project-reference outputs, 16 incomplete compilation-reference sets, 36 incomplete compiler-option evaluations, and 191 partial evaluator analyses.
- 9,790 diagnostics are Roslyn errors produced under incomplete semantic inputs. They must not be interpreted as actual HeroService build failures; the GitHub quality workflow had already built and tested the solution successfully.

The raw violation count and heuristic scores must not be used as a refactoring backlog. Each finding is classified by source evidence, testability, and architectural value.

## Classification

### A. Actionable .NET production-code improvements

| Target | Report signal | Source evidence | Action |
|---|---|---|---|
| `HeroProgressionSeeder.cs` | Previous complexity/maintainability finding | Thirty repeated progression rows and identical persistence steps. | Completed: immutable typed progression catalogue and one shared persistence loop. The finding disappeared in the follow-up scan. |
| `HeroSeeder.cs` | Complexity estimate 27 | Thirty repeated hero construction blocks duplicated stat, affiliation, skill-kit, lore, and persistence orchestration. | Completed: extracted all 30 definitions into immutable typed seed records and one ordered execution path. |
| `SkillSeeder.cs` | Maintainability score 57.54 | One 3,381-line method held 150 skill definitions across six classes. The shared entity-creation/persistence helper was already centralized; the remaining issue was catalogue navigation and grouping. | Completed: separated the existing definition blocks into six class-scoped catalogues and retained one shared creation helper and one final unit-of-work commit. |
| `Skills/Index.razor.cs` | Complexity estimate 15 | One nested predicate combined skill, type, hero, class, and effect matching. Five skill-kit slots were independently enumerated twice. | Completed: extracted named filtering predicates, centralized slot enumeration, and built the association projection in one pass. Added bUnit coverage for hero name, class, and effect search. |

#### Persistence invariants preserved

- The hero roster remains 30 entries in the original order, with five heroes per class.
- All 17 base-stat values, class/archetype/mythology/culture links, five skill slots, and lore strings were copied from the original source definitions.
- All 150 skill definitions remain in their original per-hero order: five per hero and 25 per class.
- Existing factory and repository abstractions remain the only entity creation and persistence path.
- Existing seed idempotency guards and explicit missing-reference failures remain.
- The persistence unit of work is still committed once after the complete seed operation.
- No domain entity, API contract, persistence schema, or cross-service dependency was introduced.

### B. Unity findings: source-reviewed, not changed without CI coverage

The repository's current `.github/workflows/quality.yml` builds and tests the .NET 10 solution and runs Admin browser tests. It does not compile or run the Unity project. Changing Unity runtime/editor code without a GitHub validation path would leave regressions undetected, contrary to the repository's validation policy.

| Target | Report signal | Source assessment | Decision |
|---|---|---|---|
| `UnityHttpClient.cs` | Complexity 25; maintainability 40 | Dense URL/path validation is security-sensitive and should be decomposed only with tests for every accepted/rejected path. | Defer until Unity compilation and tests run in GitHub Actions. |
| `PlayerMovement.cs` | Complexity 15 and 11; maintainability 65 | Update/input handling mixes input gating, gravity, movement, and rotation. | Valid decomposition candidate; defer pending Unity CI. |
| `PlayerTargeting.cs` | Complexity 16; maintainability 62.5 | Target discovery combines candidate filtering, nearest-target selection, and diagnostic logging. | Valid decomposition candidate; defer pending Unity CI. |
| `HeroSpawner.cs` | Complexity 16 | Spawn orchestration combines instantiation, local-player wiring, NPC setup, and UI slot wiring. | Valid responsibility split; defer pending Unity CI. |
| `HeroShowcaseCarousel.cs` | Complexity 16; maintainability 62.5 | Display refresh handles navigation state, empty/loading/failure states, and current-hero rendering. | Valid decomposition candidate; defer pending Unity CI. |
| `SafeAreaEdgePadding.cs` | Complexity 12 | Horizontal and vertical edge-offset calculations repeat the same anchor decision structure. | Small pure-helper extraction candidate; defer pending Unity CI. |
| `Homescenebuilder.cs` | Complexity 34 and 11; maintainability 10.3 | Scene generation and validation are large editor responsibilities. The BuilderPattern finding is a false positive: this is a static Unity Editor scene-construction utility, not a fluent builder API. | Responsibility split is justified, but defer until Unity Editor scripts are compiled/validated in CI. |
| `MainMenuSceneLoader.cs` | Complexity 11 | A compact coroutine with explicit loading and failure states. | No independent refactor justified yet. |

### C. Findings that should not trigger source refactoring

| Target | Why the signal is misleading | Decision |
|---|---|---|
| `ProfilePanelPresenter.cs`, `HomeLandingPresenter.cs` | Most decision points are independent null guards around optional UI references. The source does not show meaningful nested business logic. | Retain; do not collapse defensive guards merely to lower a score. |
| `MatchHUDPresenter.cs` | Timer, state, and result rendering are already separated into focused methods. | Retain. |
| `Heroes/Create.razor.cs` | Validation and submit lifecycle are short, explicit, and independently understandable. | Retain. |
| `SkillEffectTheme.cs`, `HeroClassTheme.cs` | Exhaustive semantic mapping tables with intentional fallback values. | Retain; do not split switch mappings for score movement. |
| `HeroClient.cs` | Optional filters are straightforward query construction. | Retain unless a concrete defect justifies extraction. |
| `ReconnectModal.razor.js` | Blazor JS interop colocated-file naming may intentionally use this suffix. | Do not rename without framework-specific evidence. |
| `SkillEffectSnapshot.cs`, `SkillEffectSnapshotDto.cs` | Flat immutable snapshot and contract mirror are intentional consumption shapes. | Preserve shape and client contract. |
| `HeroModifier.cs`, `SkillModifier.cs`, `SkillBaseStats.cs` | Domain state assignment and validation are not evidence of a maintainability defect. | Do not split domain entities to satisfy a heuristic. |
| `ApplicationDbContextModelSnapshot.cs` and timestamped migrations | EF-generated artifacts and generated migration identity. | Exclude from generic maintainability and naming refactoring. |

### D. Logging hygiene finding

The three `AEG-INF-R2` results are project-level scores without source file attribution. Repository search found `Console.WriteLine` in architecture-test/reporting code, not production services. Unity `Debug.Log` calls use the engine's native logging facility; replacing them with .NET `ILogger` without a Unity logging integration would be inappropriate. No production console/print defect was established.

Decision: no production logging changes in this checkpoint. Aegis should distinguish production logging from test diagnostics and Unity engine logging before this aggregate finding is treated as actionable.

### E. Analysis reliability work (Aegis-side, not HeroService refactoring)

The report contains `CSharpProjectReferenceOutputUnavailable`, `CSharpCompilationReferencesIncomplete`, `CSharpCompilerOptionsNotFullyEvaluated`, and `TypeScriptWorkerNotConfigured`.

These limitations mean semantic findings and coverage-adjusted health must be interpreted cautiously. They are not reasons to alter HeroService source. Aegis should receive verified project outputs, complete compiler inputs, and a configured TypeScript worker before its coverage score is treated as representative.

## Execution plan

### Checkpoints 1–3 — Completed in this maintainability batch

1. **Progression seeding:** completed in the previous checkpoint; immutable 30-row catalogue and shared persistence path.
2. **Hero catalogue seeding:** completed; 30 typed hero definitions and catalogue regression tests.
3. **Skill catalogue seeding:** completed; six class-scoped definition groups, 150 preserved skill creation calls, and stable group-order tests.
4. **Admin skill library:** completed; decomposed filters, consolidated slot enumeration, and bUnit coverage.

### Checkpoint 4 — Reassess findings

Run Aegis against the merged code and compare:

- findings by rule and exact source location;
- evaluator evidence and method-level attribution;
- production versus generated/test source scope;
- whether the three .NET targets disappear or materially improve;
- semantic-analysis diagnostics and coverage completeness.

### Future Unity validation checkpoint

Before modifying Unity files, establish a GitHub Actions Unity compilation/test workflow that can validate runtime scripts and Editor scripts. Then address the deferred candidates in isolated slices, preserving security validation and gameplay behavior.

## Acceptance criteria

- No gameplay values, seed order, entity lifecycle, or persisted schema changes.
- No new cross-service dependency or public contract.
- Seed execution remains idempotent.
- Missing required catalogue references still fail explicitly.
- Catalogue tests preserve roster structure and representative exact values.
- Skill seed groups retain the original class and per-hero order.
- Admin bUnit tests preserve search behavior across skill, hero, class, and effect text.
- GitHub Actions is green before merge.
- Aegis improvements are accepted only when supported by better evidence, not merely a higher score.
