# Dead City — Game Journal

Development log for Dead City: Idle Defense. All major decisions, task completions, QA reviews, and balance changes are recorded here.

---

## Major Game Decisions

### Dual-Resource System
- **Date:** 2026-03-09
- **Decision:** Use two primary currencies — Coins (from combat) and Supplies (from city) — with cross-dependency
- **Rationale:** Creates meaningful tension between TD and idle layers; neither can be ignored
- **Impact:** Core loop design, all economy systems

### 75% Tower Sell Refund
- **Date:** 2026-03-09
- **Decision:** Selling a tower refunds 75% of total invested (base cost + all upgrade costs)
- **Rationale:** Encourages experimentation without punishing mistakes too harshly
- **Impact:** Tower economy, `Balance/towers.csv`

### Special Wave Every 10 Waves
- **Date:** 2026-03-09
- **Decision:** Every 10th wave is a special wave with a boss zombie (100× HP, bonus Coins)
- **Rationale:** Provides milestone moments and breaks up routine wave monotony
- **Impact:** Wave system, `Balance/waves.csv`

### Balance CSVs as Single Source of Truth
- **Date:** 2026-03-09
- **Decision:** All balance parameters stored in CSV files in `/Balance` folder, never hardcoded in C#
- **Rationale:** Allows balance-designer agent to tune the game without touching code; enables rapid iteration
- **Impact:** All game systems, all agents must follow this rule

---

## Development Log

### 2026-03-09 — Project Setup

#### Infrastructure Setup
- **Summary:** Created multi-agent workspace with 7 specialized agents (PM, Game Dev, QA Tester, Balance Designer, Systems Architect, Monetization, UI/UX). Created CLAUDE.md project brief aligned with GDD v0.1. Created ROADMAP.md with 7 development stages (46 tasks total). Created 4 slash commands (`/next-stage`, `/qa-check`, `/balance-update`, `/new-decision`). Created GAME_JOURNAL.md for decision and progress tracking.
- **Files created:**
  - `CLAUDE.md` — Project brief and conventions
  - `ROADMAP.md` — 7-stage development roadmap
  - `GAME_JOURNAL.md` — This file
  - `.claude/agents/pm.md`
  - `.claude/agents/game-dev.md`
  - `.claude/agents/qa-tester.md`
  - `.claude/agents/balance-designer.md`
  - `.claude/agents/systems-architect.md`
  - `.claude/agents/monetization.md`
  - `.claude/agents/ui-ux.md`
  - `.claude/commands/next-stage.md`
  - `.claude/commands/qa-check.md`
  - `.claude/commands/balance-update.md`
  - `.claude/commands/new-decision.md`
- **Status:** Day 0 complete. Ready to begin Stage 1 — Foundation.

### Task 1.1: Create folder structure and assembly definitions
- **Agent:** systems-architect
- **Files created/modified:** `Assets/Scripts/Core/`, `Assets/Scripts/Towers/`, `Assets/Scripts/Enemies/`, `Assets/Scripts/City/`, `Assets/Scripts/Economy/`, `Assets/Scripts/UI/`, `Assets/Scripts/Data/`, `Assets/Scripts/Monetization/`, `Assets/Tests/EditMode/`, `Assets/Tests/PlayMode/`, `Assets/Prefabs/`, `Assets/ScriptableObjects/`, `Assets/Art/`, `Assets/Audio/`, `Assets/Plugins/`, `Balance/`, 10 `.asmdef` files
- **Balance CSVs created/updated:** None
- **Summary:** Created the full project folder structure per CLAUDE.md conventions and 10 assembly definitions (IdleTD.Core, IdleTD.Economy, IdleTD.Towers, IdleTD.Enemies, IdleTD.City, IdleTD.UI, IdleTD.Data, IdleTD.Monetization, IdleTD.Tests.EditMode, IdleTD.Tests.PlayMode) with proper inter-assembly references and test constraints.

### Task 1.2: Implement EventBus system
- **Agent:** systems-architect
- **Files created/modified:** `Assets/Scripts/Core/EventBus.cs`, `Assets/Scripts/Core/GameEvents.cs`
- **Balance CSVs created/updated:** None
- **Summary:** Implemented a static typed EventBus with Subscribe/Unsubscribe/Publish/Clear methods using struct events and an IGameEvent marker interface. Defined all initial game events covering economy, combat, towers, city/buildings, gate, prestige, and session lifecycle. CurrencyType enum placed in Core to avoid circular assembly dependencies.

### Task 1.3: Implement ServiceLocator
- **Agent:** systems-architect
- **Files created/modified:** `Assets/Scripts/Core/ServiceLocator.cs`, `Assets/Scripts/Core/IService.cs`
- **Balance CSVs created/updated:** None
- **Summary:** Implemented a static ServiceLocator with Register/Get/TryGet/Unregister/Clear methods and an IService interface with Initialize/Shutdown lifecycle hooks. Services are auto-initialized on registration and auto-shutdown on removal or Clear.

### Task 1.8: Create GameManager bootstrap scene
- **Agent:** game-dev
- **Files created/modified:** `Assets/Scripts/Core/GameManager.cs`, `Assets/Scenes/Bootstrap.unity`
- **Balance CSVs created/updated:** None
- **Summary:** Created GameManager MonoBehaviour as the bootstrap entry point — registers all services in dependency order (CSVLoader → SaveManager → TimeManager → CurrencyManager), restores save state, publishes OfflineEarningsCalculatedEvent, handles auto-save (60s interval), app pause/quit saves, and DontDestroyOnLoad singleton. Created Bootstrap.unity scene with Camera and GameManager GameObject. **User action required:** open Bootstrap scene in Unity and add the GameManager component to the GameManager GameObject.

### Task 1.7: Build TimeManager (offline time tracking)
- **Agent:** systems-architect
- **Files created/modified:** `Assets/Scripts/Core/TimeManager.cs`
- **Balance CSVs created/updated:** None (economy.csv already had max_offline_hours and offline_income_rate from task 1.5)
- **Summary:** Implemented TimeManager as an IService that calculates offline elapsed time by comparing SaveManager's last save timestamp to session start. Reads max_offline_hours (4h cap) and offline_income_rate from economy.csv. Provides Tick() for frame-based session tracking, and exposes capped/raw offline seconds for the idle income pipeline.

### Task 1.6: Build SaveManager (local JSON serialization)
- **Agent:** systems-architect
- **Files created/modified:** `Assets/Scripts/Core/SaveManager.cs`, `Assets/Scripts/Core/SaveData.cs`
- **Balance CSVs created/updated:** None
- **Summary:** Implemented SaveData as a serializable container for all persistent state (currencies, wave progress, buildings, towers, prestige, stats) with a static CreateNew() factory. Implemented SaveManager as an IService with JSON save/load to persistentDataPath, automatic backup rotation, corruption recovery from backup, and ISO 8601 timestamps. Publishes GameSavedEvent/GameLoadedEvent.

### Task 1.5: Build CurrencyManager (Coins, Supplies, Memories)
- **Agent:** game-dev
- **Files created/modified:** `Assets/Scripts/Economy/CurrencyManager.cs`, `Assets/Scripts/Economy/CurrencyType.cs`
- **Balance CSVs created/updated:** `Balance/economy.csv` (starting_coins=50, starting_supplies=0, starting_memories=0, max_offline_hours=4, offline_income_rate=1.0)
- **Summary:** Created economy.csv with all starting values and offline params per GDD. Implemented CurrencyManager as an IService with Add/TrySpend/SetAmount/ResetToStarting, reading starting values from CSV. All mutations publish CurrencyChangedEvent or InsufficientFundsEvent. CurrencyTypeExtensions provides display names and CSV key mapping.

### Task 1.4: Build CSV loader utility
- **Agent:** game-dev
- **Files created/modified:** `Assets/Scripts/Core/CSVLoader.cs`, `Assets/Scripts/Core/BalanceTable.cs`
- **Balance CSVs created/updated:** None
- **Summary:** Implemented CSVLoader (static, cached, loads from project-root Balance/ in editor and StreamingAssets/Balance/ in builds) and BalanceTable (typed accessors for string/int/float/double/bool by row key or index, with InvariantCulture parsing, comment/empty-line support, and quoted-field handling).

### Task 1.9: QA — Foundation stage tests
- **Agent:** qa-tester
- **Files created/modified:** `Assets/Tests/EditMode/EventBusTests.cs`, `Assets/Tests/EditMode/CSVLoaderTests.cs`, `Assets/Tests/EditMode/CurrencyManagerTests.cs`, `Assets/Tests/EditMode/SaveManagerTests.cs`, `Assets/Scripts/Bootstrap/GameManager.cs` (moved from Core), `Assets/Scripts/Bootstrap/IdleTD.Bootstrap.asmdef` (new)
- **Balance CSVs created/updated:** None
- **Summary:** Wrote 108 EditMode unit tests covering EventBus (subscribe/unsubscribe/publish/clear/snapshot safety), CSVLoader & BalanceTable (parsing, typed accessors, comments, quoted fields, case-insensitive keys, error handling), CurrencyManager (initialization from CSV, add/spend/afford/set/reset/snapshot/restore, event publishing, edge cases), and SaveManager (CreateNew defaults, save/load round-trips for all data types, backup rotation, corruption recovery, delete/timestamp). Fixed pre-existing circular dependency bug: moved GameManager from Core to new Bootstrap assembly (Core cannot reference Economy). All 108 tests pass.

### QA Review: Stage 1 — Foundation
- **Result:** PASS
- **Reviewed files:**
  - `Assets/Scripts/Core/EventBus.cs` — Static typed event bus, struct events, snapshot during publish
  - `Assets/Scripts/Core/GameEvents.cs` — All game events + CurrencyType enum in Core
  - `Assets/Scripts/Core/IService.cs` — Marker interface with Initialize/Shutdown lifecycle
  - `Assets/Scripts/Core/ServiceLocator.cs` — Static service registry with auto-init/shutdown
  - `Assets/Scripts/Core/CSVLoader.cs` — CSV parser with caching, editor/build path switching
  - `Assets/Scripts/Core/BalanceTable.cs` — Typed accessors, case-insensitive keys, error handling
  - `Assets/Scripts/Core/SaveManager.cs` — JSON save/load, backup rotation, corruption recovery
  - `Assets/Scripts/Core/SaveData.cs` — Serializable container for all persistent state
  - `Assets/Scripts/Core/TimeManager.cs` — Offline time calculation, CSV-driven caps
  - `Assets/Scripts/Economy/CurrencyManager.cs` — CSV-driven starting values, event publishing
  - `Assets/Scripts/Economy/CurrencyType.cs` — Extension methods for display names and CSV keys
  - `Assets/Scripts/Bootstrap/GameManager.cs` — Bootstrap entry point (moved from Core in task 1.9)
  - `Assets/Scripts/Bootstrap/IdleTD.Bootstrap.asmdef` — New assembly (created in task 1.9)
  - `Assets/Tests/EditMode/EventBusTests.cs` — 11 tests
  - `Assets/Tests/EditMode/CSVLoaderTests.cs` — 25 tests
  - `Assets/Tests/EditMode/CurrencyManagerTests.cs` — 30 tests
  - `Assets/Tests/EditMode/SaveManagerTests.cs` — 22 tests (+ 20 parameterized = 108 total)
  - `Balance/economy.csv` — 5 economy parameters
  - 11 `.asmdef` files (10 original + 1 Bootstrap)
- **Issues found:**
  - Circular dependency bug found and fixed in task 1.9: GameManager was in IdleTD.Core but imported IdleTD.Economy. Resolved by creating IdleTD.Bootstrap assembly. No remaining issues.
- **Hardcoded values:** None found. All balance parameters (starting_coins=50, starting_supplies=0, starting_memories=0, max_offline_hours=4, offline_income_rate=1.0) come from `Balance/economy.csv`. TimeManager defaults (4h, 1.0) only used as fallback if CSV fails to load, with error logging.
- **Missing CSVs:** None. `Balance/economy.csv` exists with all required keys.
- **GDD compliance:**
  - Currency names: Coins, Supplies, Memories — correct per GDD
  - Starting Coins: 50 — correct per GDD
  - Starting Supplies: 0 — correct (Mine starts at Level 1 but building system not yet built)
  - Offline cap: 4 hours — correct per GDD
  - SaveData.currentWave starts at 1 — correct per GDD (Wave 1 is first wave)
  - Event-driven architecture — all currency mutations publish events, no tight coupling
  - IService interface prefixed with `I` — correct per conventions
  - One MonoBehaviour per file — correct (only GameManager is a MonoBehaviour)
- **Test coverage:** 108 EditMode tests, all passing. Coverage includes:
  - EventBus: subscribe, unsubscribe, publish, clear, multi-subscriber, cross-event isolation, snapshot safety during dispatch, edge cases
  - CSVLoader/BalanceTable: parsing, comments, empty lines, quoted fields, all typed accessors (int/float/double/bool), case-insensitive lookup, error handling, economy.csv integration
  - CurrencyManager: CSV initialization, add/spend/afford/set, event publishing, insufficient funds, reset with memory preservation, snapshot/restore, negative value clamping, overflow safety
  - SaveManager: CreateNew defaults, save/load round-trips (currencies, waves, buildings, towers, prestige, stats), backup rotation, corruption recovery (corrupt primary, empty primary, both corrupt), delete, timestamps
- **Notes:**
  - ROADMAP task 1.8 journal entry still references old path `Assets/Scripts/Core/GameManager.cs` — this is accurate historically (it was created there, later moved in 1.9)
  - Bootstrap scene exists but GameManager component needs to be manually added by user in Unity Editor (documented in task 1.8 journal entry)
  - GDD discrepancies noted in previous journal entry still unresolved — recommend addressing via `/new-decision` before Stage 3 (City buildings) where cost/generation formulas matter

### Stage 1 — QA APPROVED
- **Date:** 2026-03-09
- **All tasks reviewed and passing.**

### Task 2.1: Build grid system (6x8)
- **Agent:** game-dev
- **Files created/modified:** `Assets/Scripts/Core/GridManager.cs`, `Assets/Scripts/Core/GridCell.cs`
- **Balance CSVs created/updated:** `Balance/grid.csv` (columns=6, rows=8, cell_size=1.0)
- **Summary:** Created GridCell (pure C# class tracking occupancy, blocked state, and world position) and GridManager (IService with CSV-driven dimensions, grid-to-world/world-to-grid coordinate conversion, tower placement/removal, 4-directional neighbor queries for A* pathfinding, walkable neighbor filtering, and grid reset for prestige). Grid is centered horizontally with row 0 at the bottom (gate) and row max at the top (spawn).

### Task 2.2: Implement A* pathfinding
- **Agent:** game-dev
- **Files created/modified:** `Assets/Scripts/Enemies/Pathfinder.cs`, `Assets/Scripts/Enemies/PathNode.cs`
- **Balance CSVs created/updated:** None
- **Summary:** Created PathNode (A* search node wrapping GridCell with G/H/F costs and parent reference) and Pathfinder (A* implementation using Manhattan distance heuristic with uniform movement cost). Pathfinder supports FindPath between arbitrary cells, FindPathToGate (finds shortest path to any bottom-row cell), HasPath (existence check), and HasAnySpawnToGatePath (validates tower placement won't block all routes). Uses node pooling to reduce allocations across repeated queries.

### Task 2.3: Build TowerBase and tower placement on grid
- **Agent:** game-dev
- **Files created/modified:** `Assets/Scripts/Towers/TowerData.cs`, `Assets/Scripts/Towers/TowerBase.cs`, `Assets/Scripts/Towers/TowerPlacer.cs`
- **Balance CSVs created/updated:** `Balance/towers.csv` (4 tower types: gatling/cannon/sniper/frost with base_cost, base_damage, base_range, base_fire_rate, unlock_wave, upgrade_cost_base, upgrade_cost_scaling=1.5, damage_scaling=1.2, range_scaling, fire_rate_scaling, sell_refund_pct=0.75)
- **Summary:** Created TowerData (immutable data container with level-scaled stat calculations), TowerBase (MonoBehaviour holding runtime tower state, level, investment tracking, upgrade logic with event publishing), and TowerPlacer (IService that loads tower types from CSV, validates placement via GridManager/CurrencyManager, handles path-blocking validation via injectable delegate to avoid Towers→Enemies circular dependency, and manages tower selling with 75% refund per GDD). Four tower types defined: Gatling (wave 1, 100 Supplies), Cannon (wave 25, 200), Sniper (wave 50, 300), Frost (wave 100, 250).

### Task 2.4: Implement tower targeting and shooting
- **Agent:** game-dev
- **Files created/modified:** `Assets/Scripts/Towers/TowerTargeting.cs`, `Assets/Scripts/Towers/Projectile.cs`, `Assets/Scripts/Core/IDamageable.cs`
- **Balance CSVs created/updated:** None (towers.csv already has range, damage, fire rate)
- **Summary:** Created IDamageable interface in Core (decouples Towers from Enemies assembly), TowerTargeting MonoBehaviour (finds closest IDamageable via Physics.OverlapSphereNonAlloc within CSV-driven range, fires projectiles at CSV-driven fire rate, with editor gizmo for range visualization), and Projectile MonoBehaviour (moves toward target at configurable speed, deals damage on arrival, self-destructs on hit/target-lost/timeout, designed for future object pooling).

### Task 2.5: Implement tower upgrade and sell system
- **Agent:** game-dev
- **Files created/modified:** `Assets/Scripts/Towers/TowerUpgradeSystem.cs`
- **Balance CSVs created/updated:** None (towers.csv already has upgrade_cost_scaling, damage_scaling, sell_refund_pct)
- **Summary:** Created TowerUpgradeSystem IService that coordinates tower upgrade and sell operations — validates affordability, deducts Supplies via CurrencyManager, delegates upgrade to TowerBase and sell to TowerPlacer. Includes TowerStats snapshot class for UI display (current + next-level stats) and UpgradeResult enum.

#### GDD Discrepancies Noted
The following discrepancies between the GDD v0.1 and CLAUDE.md should be resolved via `/new-decision`:
- GDD resource table lists resource_2 as "Gems" but body text uses "Supplies" — CLAUDE.md uses "Supplies"
- GDD tech stack says AppLovin MAX + AdMob for ads, CLAUDE.md originally said Unity Ads — GDD is authoritative
- GDD specifies portrait orientation — not yet reflected in CLAUDE.md
- GDD bundle ID: `com.shinyheadgames.deadcity` — not yet in CLAUDE.md
- GDD building cost formula uses `1.2^level` but generation also uses `1.2^level`; CLAUDE.md says costs are `1.5^level` — GDD building reference table is authoritative per building

### Task 2.6: Build EnemyBase and zombie movement
- **Agent:** game-dev
- **Files created/modified:** `Assets/Scripts/Enemies/EnemyData.cs`, `Assets/Scripts/Enemies/EnemyBase.cs`, `Assets/Scripts/Enemies/EnemyMovement.cs`
- **Balance CSVs created/updated:** `Balance/zombies.csv` (4 zombie types: walker/runner/brute/boss with base_hp, speed, coin_reward, damage_to_gate)
- **Summary:** Created EnemyData (immutable data container with wave-scaled HP via `base_hp × 1.05^(wave-1)` per GDD), EnemyBase (MonoBehaviour implementing IDamageable with HP tracking, death/gate-reach events, static entity ID generation), and EnemyMovement (MonoBehaviour following A* path cell-by-cell at CSV-driven speed, with path recalculation support for mid-wave tower placement). Four zombie types defined: Walker (1 HP, speed 1.0), Runner (0.5 HP, speed 2.0), Brute (3 HP, speed 0.5), Boss (100 HP, speed 0.8).
