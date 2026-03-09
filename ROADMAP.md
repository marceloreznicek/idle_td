# Dead City — Development Roadmap

> **Current Stage: 2 — Fight Screen (Tower Defense Core)**

---

## Rules
- No stage can start before the previous stage is QA approved (via `/qa-check`)
- Every completed task must end with a GAME_JOURNAL.md append
- No hardcoded balance values — all balance params go to `/Balance` CSVs
- Tasks are executed one at a time via `/next-stage`
- Each task lists: what to build, owning agent, files touched, and Balance CSV dependencies

---

## Stage 1 — Foundation

Project scaffolding, core architecture, and the systems everything else depends on.

- [x] **1.1 Create folder structure and assembly definitions** *(2026-03-09)*
  - Agent: `systems-architect`
  - Files: `Assets/Scripts/Core/`, `Assets/Scripts/Towers/`, `Assets/Scripts/Enemies/`, `Assets/Scripts/City/`, `Assets/Scripts/Economy/`, `Assets/Scripts/UI/`, `Assets/Scripts/Data/`, `Assets/Scripts/Monetization/`, `Assets/Tests/EditMode/`, `Assets/Tests/PlayMode/`, all `.asmdef` files
  - Balance CSVs: None

- [x] **1.2 Implement EventBus system** *(2026-03-09)*
  - Agent: `systems-architect`
  - Files: `Assets/Scripts/Core/EventBus.cs`, `Assets/Scripts/Core/GameEvents.cs`
  - Balance CSVs: None

- [x] **1.3 Implement ServiceLocator** *(2026-03-09)*
  - Agent: `systems-architect`
  - Files: `Assets/Scripts/Core/ServiceLocator.cs`, `Assets/Scripts/Core/IService.cs`
  - Balance CSVs: None

- [x] **1.4 Build CSV loader utility** *(2026-03-09)*
  - Agent: `game-dev`
  - Files: `Assets/Scripts/Core/CSVLoader.cs`, `Assets/Scripts/Core/BalanceTable.cs`
  - Balance CSVs: None (this is the loader itself)

- [x] **1.5 Build CurrencyManager (Coins, Supplies, Memories)** *(2026-03-09)*
  - Agent: `game-dev`
  - Files: `Assets/Scripts/Economy/CurrencyManager.cs`, `Assets/Scripts/Economy/CurrencyType.cs`
  - Balance CSVs: `Balance/economy.csv` (starting Coins, starting Supplies)

- [x] **1.6 Build SaveManager (local JSON serialization)** *(2026-03-09)*
  - Agent: `systems-architect`
  - Files: `Assets/Scripts/Core/SaveManager.cs`, `Assets/Scripts/Core/SaveData.cs`
  - Balance CSVs: None

- [x] **1.7 Build TimeManager (offline time tracking)** *(2026-03-09)*
  - Agent: `systems-architect`
  - Files: `Assets/Scripts/Core/TimeManager.cs`
  - Balance CSVs: `Balance/economy.csv` (max offline hours, offline income rate)

- [x] **1.8 Create GameManager bootstrap scene** *(2026-03-09)*
  - Agent: `game-dev`
  - Files: `Assets/Scenes/Bootstrap.unity`, `Assets/Scripts/Core/GameManager.cs`
  - Balance CSVs: None

- [x] **1.9 QA: Foundation stage tests** *(2026-03-09)*
  - Agent: `qa-tester`
  - Files: `Assets/Tests/EditMode/EventBusTests.cs`, `Assets/Tests/EditMode/CurrencyManagerTests.cs`, `Assets/Tests/EditMode/CSVLoaderTests.cs`, `Assets/Tests/EditMode/SaveManagerTests.cs`
  - Balance CSVs: None

---

## Stage 2 — Fight Screen (Tower Defense Core)

The 6×8 grid, tower placement, zombie spawning, pathfinding, and the city gate.

- [x] **2.1 Build grid system (6×8)** *(2026-03-09)*
  - Agent: `game-dev`
  - Files: `Assets/Scripts/Core/GridManager.cs`, `Assets/Scripts/Core/GridCell.cs`
  - Balance CSVs: `Balance/grid.csv` (columns, rows)

- [x] **2.2 Implement A* pathfinding** *(2026-03-09)*
  - Agent: `game-dev`
  - Files: `Assets/Scripts/Enemies/Pathfinder.cs`, `Assets/Scripts/Enemies/PathNode.cs`
  - Balance CSVs: None

- [x] **2.3 Build TowerBase and tower placement on grid** *(2026-03-09)*
  - Agent: `game-dev`
  - Files: `Assets/Scripts/Towers/TowerBase.cs`, `Assets/Scripts/Towers/TowerPlacer.cs`, `Assets/Scripts/Towers/TowerData.cs`
  - Balance CSVs: `Balance/towers.csv` (tower types, base cost, damage, range, fire rate, unlock wave)

- [x] **2.4 Implement tower targeting and shooting** *(2026-03-09)*
  - Agent: `game-dev`
  - Files: `Assets/Scripts/Towers/TowerTargeting.cs`, `Assets/Scripts/Towers/Projectile.cs`
  - Balance CSVs: `Balance/towers.csv`

- [x] **2.5 Implement tower upgrade and sell system** *(2026-03-09)*
  - Agent: `game-dev`
  - Files: `Assets/Scripts/Towers/TowerUpgradeSystem.cs`
  - Balance CSVs: `Balance/towers.csv` (upgrade cost scaling, stat growth per level, sell refund %)

- [x] **2.6 Build EnemyBase and zombie movement** *(2026-03-09)*
  - Agent: `game-dev`
  - Files: `Assets/Scripts/Enemies/EnemyBase.cs`, `Assets/Scripts/Enemies/EnemyMovement.cs`, `Assets/Scripts/Enemies/EnemyData.cs`
  - Balance CSVs: `Balance/zombies.csv` (zombie types, HP, speed, coin reward)

- [ ] **2.7 Build WaveSpawner and wave scaling**
  - Agent: `game-dev`
  - Files: `Assets/Scripts/Enemies/WaveSpawner.cs`, `Assets/Scripts/Enemies/WaveData.cs`
  - Balance CSVs: `Balance/waves.csv` (base count, count scaling 1.15x, HP scaling 1.05x, special wave interval, boss HP multiplier, inter-wave timer)

- [ ] **2.8 Build CityGate health system**
  - Agent: `game-dev`
  - Files: `Assets/Scripts/Core/CityGate.cs`
  - Balance CSVs: `Balance/city_gate.csv` (base HP, zombie contact DPS, regen rate per carpentry level)

- [ ] **2.9 Implement Coin drops on zombie kill**
  - Agent: `game-dev`
  - Files: `Assets/Scripts/Enemies/LootDropper.cs`
  - Balance CSVs: `Balance/zombies.csv` (coin reward per type), `Balance/waves.csv` (boss bonus coins)

- [ ] **2.10 Create Fight scene with grid and spawn point**
  - Agent: `game-dev`
  - Files: `Assets/Scenes/Fight.unity`
  - Balance CSVs: None

- [ ] **2.11 QA: Fight screen tests**
  - Agent: `qa-tester`
  - Files: `Assets/Tests/EditMode/PathfinderTests.cs`, `Assets/Tests/EditMode/WaveSpawnerTests.cs`, `Assets/Tests/EditMode/TowerTargetingTests.cs`, `Assets/Tests/PlayMode/FightIntegrationTests.cs`
  - Balance CSVs: None

---

## Stage 3 — City Screen (Idle Layer)

Buildings, Supplies generation, upgrade system, and offline progress.

- [ ] **3.1 Build CityManager and building slot system**
  - Agent: `game-dev`
  - Files: `Assets/Scripts/City/CityManager.cs`, `Assets/Scripts/City/BuildingSlot.cs`
  - Balance CSVs: `Balance/buildings.csv` (building names, slot count)

- [ ] **3.2 Implement CityBuilding with upgrade and generation logic**
  - Agent: `game-dev`
  - Files: `Assets/Scripts/City/CityBuilding.cs`, `Assets/Scripts/City/BuildingData.cs`
  - Balance CSVs: `Balance/buildings.csv` (base output, base upgrade cost, cost scaling 1.5x, generation scaling 1.2x, unlock condition)

- [ ] **3.3 Implement all 5 buildings (Mine, Wall, Carpentry, Refinery, Bank)**
  - Agent: `balance-designer`
  - Files: None (data only)
  - Balance CSVs: `Balance/buildings.csv` (full stats for all 5 buildings per GDD)

- [ ] **3.4 Build IdleIncomeCalculator (online + offline)**
  - Agent: `game-dev`
  - Files: `Assets/Scripts/Economy/IdleIncomeCalculator.cs`
  - Balance CSVs: `Balance/economy.csv` (offline cap hours, offline rate multiplier)

- [ ] **3.5 Build offline earnings screen**
  - Agent: `game-dev`
  - Files: `Assets/Scripts/UI/OfflineEarningsPanel.cs`
  - Balance CSVs: `Balance/economy.csv`

- [ ] **3.6 Create City scene with building slots**
  - Agent: `game-dev`
  - Files: `Assets/Scenes/City.unity`
  - Balance CSVs: None

- [ ] **3.7 Implement screen swipe navigation (City ↔ Fight)**
  - Agent: `game-dev`
  - Files: `Assets/Scripts/UI/ScreenSwipeController.cs`
  - Balance CSVs: None

- [ ] **3.8 QA: City screen and idle income tests**
  - Agent: `qa-tester`
  - Files: `Assets/Tests/EditMode/BuildingTests.cs`, `Assets/Tests/EditMode/IdleIncomeTests.cs`, `Assets/Tests/PlayMode/CityIntegrationTests.cs`
  - Balance CSVs: None

---

## Stage 4 — Prestige System

The meta-progression loop: Memories, permanent multipliers, prestige shop.

- [ ] **4.1 Build PrestigeManager (reset + reward logic)**
  - Agent: `game-dev`
  - Files: `Assets/Scripts/Economy/PrestigeManager.cs`
  - Balance CSVs: `Balance/prestige.csv` (trigger wave, token formula base, formula exponent 1.05)

- [ ] **4.2 Define prestige shop items and multiplier tiers**
  - Agent: `balance-designer`
  - Files: None (data only)
  - Balance CSVs: `Balance/prestige.csv` (shop items, multiplier per purchase, cost per tier)

- [ ] **4.3 Build prestige shop UI**
  - Agent: `game-dev`
  - Files: `Assets/Scripts/UI/PrestigeShopPanel.cs`
  - Balance CSVs: `Balance/prestige.csv`

- [ ] **4.4 Integrate prestige multipliers into CurrencyManager and IdleIncomeCalculator**
  - Agent: `game-dev`
  - Files: `Assets/Scripts/Economy/CurrencyManager.cs`, `Assets/Scripts/Economy/IdleIncomeCalculator.cs`
  - Balance CSVs: `Balance/prestige.csv`

- [ ] **4.5 Implement prestige reset flow (state reset, keep Memories + multipliers)**
  - Agent: `game-dev`
  - Files: `Assets/Scripts/Economy/PrestigeManager.cs`, `Assets/Scripts/Core/SaveManager.cs`
  - Balance CSVs: `Balance/prestige.csv`

- [ ] **4.6 QA: Prestige system tests**
  - Agent: `qa-tester`
  - Files: `Assets/Tests/EditMode/PrestigeTests.cs`, `Assets/Tests/PlayMode/PrestigeIntegrationTests.cs`
  - Balance CSVs: None

---

## Stage 5 — UI/UX Pass

HUD, panels, popups, and mobile interaction polish.

- [ ] **5.1 Build persistent HUD (Coins, Supplies, Memories, wave counter)**
  - Agent: `game-dev`
  - Files: `Assets/Scripts/UI/HUDController.cs`
  - Balance CSVs: None

- [ ] **5.2 Build tower placement popup (tap empty cell)**
  - Agent: `game-dev`
  - Files: `Assets/Scripts/UI/TowerPlacementPopup.cs`
  - Balance CSVs: `Balance/towers.csv`

- [ ] **5.3 Build tower info/upgrade popup (tap placed tower)**
  - Agent: `game-dev`
  - Files: `Assets/Scripts/UI/TowerInfoPopup.cs`
  - Balance CSVs: `Balance/towers.csv`

- [ ] **5.4 Build building upgrade panel (tap building in city)**
  - Agent: `game-dev`
  - Files: `Assets/Scripts/UI/BuildingUpgradePanel.cs`
  - Balance CSVs: `Balance/buildings.csv`

- [ ] **5.5 Build prestige HUD indicator (Memories to gain > 0)**
  - Agent: `game-dev`
  - Files: `Assets/Scripts/UI/PrestigeIndicator.cs`
  - Balance CSVs: `Balance/prestige.csv`

- [ ] **5.6 Implement wave fail / restart screen**
  - Agent: `game-dev`
  - Files: `Assets/Scripts/UI/WaveFailPanel.cs`
  - Balance CSVs: None

- [ ] **5.7 Implement special wave warning VFX (flashing screen edges)**
  - Agent: `game-dev`
  - Files: `Assets/Scripts/UI/SpecialWaveWarning.cs`
  - Balance CSVs: `Balance/waves.csv`

- [ ] **5.8 UI/UX review and safe area / aspect ratio audit**
  - Agent: `ui-ux`
  - Files: All UI scripts and scenes
  - Balance CSVs: None

- [ ] **5.9 QA: UI integration tests**
  - Agent: `qa-tester`
  - Files: `Assets/Tests/PlayMode/UIIntegrationTests.cs`
  - Balance CSVs: None

---

## Stage 6 — Balance & Progression Tuning

End-to-end balance pass, curve validation, multi-prestige simulation.

- [ ] **6.1 Full balance pass: all CSVs reviewed against GDD targets**
  - Agent: `balance-designer`
  - Files: None (data only)
  - Balance CSVs: All CSVs in `/Balance`

- [ ] **6.2 Simulate 10-prestige progression and validate pacing**
  - Agent: `balance-designer`
  - Files: None (analysis only, results appended to GAME_JOURNAL.md)
  - Balance CSVs: `Balance/prestige.csv`, `Balance/waves.csv`, `Balance/buildings.csv`, `Balance/economy.csv`

- [ ] **6.3 Validate tower unlock pacing (waves 1, 25, 50, 100)**
  - Agent: `balance-designer`
  - Files: None
  - Balance CSVs: `Balance/towers.csv`, `Balance/waves.csv`

- [ ] **6.4 Tune idle income curve for prestige pressure**
  - Agent: `balance-designer`
  - Files: None
  - Balance CSVs: `Balance/buildings.csv`, `Balance/economy.csv`

- [ ] **6.5 QA: Balance validation tests (overflow, negative, edge cases)**
  - Agent: `qa-tester`
  - Files: `Assets/Tests/EditMode/BalanceValidationTests.cs`
  - Balance CSVs: All CSVs in `/Balance`

---

## Stage 7 — Monetization & Polish

IAP, ads, Firebase integration, analytics, and launch prep.

- [ ] **7.1 Design IAP catalog and rewarded ad placements**
  - Agent: `monetization`
  - Files: None (design doc output)
  - Balance CSVs: `Balance/monetization.csv` (product IDs, prices, reward amounts, ad boost durations, daily ad caps)

- [ ] **7.2 Implement IAPManager (Unity IAP)**
  - Agent: `game-dev`
  - Files: `Assets/Scripts/Monetization/IAPManager.cs`
  - Balance CSVs: `Balance/monetization.csv`

- [ ] **7.3 Implement AdManager (AppLovin MAX + AdMob mediation)**
  - Agent: `game-dev`
  - Files: `Assets/Scripts/Monetization/AdManager.cs`
  - Balance CSVs: `Balance/monetization.csv`

- [ ] **7.4 Implement rewarded ad boosts (2x Supplies, 2x Coins, revive)**
  - Agent: `game-dev`
  - Files: `Assets/Scripts/Monetization/RewardedAdBoost.cs`
  - Balance CSVs: `Balance/monetization.csv`

- [ ] **7.5 Integrate Firebase Analytics events**
  - Agent: `systems-architect`
  - Files: `Assets/Scripts/Core/AnalyticsManager.cs`
  - Balance CSVs: None

- [ ] **7.6 Integrate Firebase Remote Config**
  - Agent: `systems-architect`
  - Files: `Assets/Scripts/Core/RemoteConfigManager.cs`
  - Balance CSVs: `Balance/economy.csv` (keys that map to Remote Config)

- [ ] **7.7 Implement cloud save sync (Firebase Firestore)**
  - Agent: `systems-architect`
  - Files: `Assets/Scripts/Core/CloudSaveManager.cs`
  - Balance CSVs: None

- [ ] **7.8 Monetization review: ethical F2P audit**
  - Agent: `monetization`
  - Files: All monetization scripts
  - Balance CSVs: `Balance/monetization.csv`

- [ ] **7.9 Final QA pass: full game loop test**
  - Agent: `qa-tester`
  - Files: `Assets/Tests/PlayMode/FullLoopTests.cs`
  - Balance CSVs: All CSVs in `/Balance`

---

## Completed

### Stage 1 — Foundation *(QA Approved 2026-03-09)*
- [x] 1.1 Create folder structure and assembly definitions
- [x] 1.2 Implement EventBus system
- [x] 1.3 Implement ServiceLocator
- [x] 1.4 Build CSV loader utility
- [x] 1.5 Build CurrencyManager (Coins, Supplies, Memories)
- [x] 1.6 Build SaveManager (local JSON serialization)
- [x] 1.7 Build TimeManager (offline time tracking)
- [x] 1.8 Create GameManager bootstrap scene
- [x] 1.9 QA: Foundation stage tests (108 tests, all passing)
