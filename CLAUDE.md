# Dead City — Idle Defense

## Game Concept
A zombie post-apocalyptic hybrid mobile game combining an idle city builder with a real-time tower defense layer. The two systems are deeply interlinked: the city generates Supplies used to build towers, and killing zombies generates Coins used to upgrade the city.

**Theme:** Zombie post-apocalyptic — ruined cities, makeshift defenses, survivor camps.

**Core Fantasy:** "I built this city from rubble and I will defend it with everything I have."

### Core Loop
1. **Place Towers** (cost: Supplies) → Towers auto-target zombies on a 6×8 grid
2. **Kill Zombies** → Zombies drop **Coins** (1 Coin per kill base)
3. **Upgrade City with Coins** → 5 buildings generate **Supplies/sec** passively (even offline, capped at 4h)
4. **Buy & Upgrade Towers with Supplies** → Stronger defense, push to higher waves
5. **Prestige at Wave 100+** → Reset city & towers, earn **Memories** (prestige tokens) → spend on permanent city production multipliers
6. **Repeat** → Each run ~50% faster than the last

### Two Screens
- **Fight Screen (TD):** Zombies spawn top, walk toward city gate at bottom. Towers placed on grid block pathing (A*). Gate has 500 base HP. Gate destroyed = wave failed.
- **City Screen (Idle):** Buildings in predefined slots. Swipe up → City, swipe down → Battlefield. Player can switch mid-wave.

### Currencies
- **Coins** — Combat reward. Dropped by zombies. Spent to upgrade City buildings.
- **Supplies** — City output. Generated passively by buildings. Spent to buy/upgrade Towers.
- **Memories** — Prestige tokens. Earned on prestige: `(wave - 100)^1.05`. Spent in prestige shop for permanent production multipliers.

### Prestige System
- **Trigger:** Reaching wave 100 (prestige available indicator shows in HUD when Memories to gain > 0)
- **Resets:** Tower levels, City progress, Coins, Supplies
- **Keeps:** Memories, permanent multipliers, unlocked content
- **Permanent bonuses:** City production % multipliers (purchased in prestige shop)
- **Infinite prestige** — no cap

### Key Balance Numbers
- Starting Coins: 50
- Starting Supplies/sec (Mine at Level 1): 1
- First tower cost: 100 Supplies
- Wave 1: 50 zombies, 1 HP each
- Coins per zombie kill (base): 1
- Building upgrade cost: `base_cost × 1.5^level`
- Building generation: `base_generation × 1.2^level`
- Zombie HP scaling: `×1.05` per wave (exponential)
- Zombie count scaling: `×1.15` per wave (exponential)
- Special wave: every 10 waves, boss with 100× HP, bonus Coins
- City gate base HP: 500 (upgradeable via Carpentry building)
- Gate regen: tied to Carpentry level
- Tower sell refund: 75% of total invested
- First prestige target: 2–3 hours active play
- Second prestige target: ~50% of first run time

### Buildings (5 at launch)
| Building | Function |
|----------|----------|
| Mine | Base Supplies generator (starts at Level 1) |
| Wall | City defense |
| Carpentry | Gate HP regen |
| Refinery | Supplies generation |
| Bank | Coin/economy bonuses |

4 buildings start locked (Level 0, inactive). Mine starts at Level 1.

### Towers
- 4 tower types at launch
- Purchased and upgraded with Supplies
- Placed on grid cells, block zombie pathing
- Target closest zombie in range
- Immovable once placed, not targeted by zombies
- Infinite upgrade cap

### Wave System
- 3s between waves
- Wave end: all zombies killed OR gate HP reaches 0
- Special wave every 10 waves (boss with 100× HP, bonus Coins)
- Gate destroyed = wave failed, player presses restart

### Offline Progression
- City buildings generate Supplies offline (capped at 4h)
- TD layer does NOT run offline
- Offline earnings screen shown on session start

## Tech Stack
- **Engine:** Unity 2022.3 LTS
- **Language:** C#
- **Backend:** Firebase (Auth, Firestore, Remote Config, Analytics, Cloud Messaging)
- **Monetization:** Unity IAP, Unity Ads
- **Target Platforms:** iOS, Android
- **Minimum Target:** 2GB RAM, OpenGL ES 3.0
- **Pathfinding:** A*

## Project Structure
```
idle_td/
├── Assets/
│   ├── Scripts/
│   │   ├── Core/           # Game managers, singletons, save system
│   │   ├── Towers/         # Tower logic, targeting, upgrades
│   │   ├── Enemies/        # Zombie spawning, pathing, loot drops
│   │   ├── City/           # City buildings, supply generation
│   │   ├── Economy/        # Currency, idle income, prestige math
│   │   ├── UI/             # Panels, HUD, menus
│   │   ├── Data/           # ScriptableObjects, configs
│   │   └── Monetization/   # IAP, ads, offers
│   ├── Prefabs/
│   ├── Scenes/
│   ├── ScriptableObjects/
│   ├── Art/
│   ├── Audio/
│   └── Plugins/
├── Balance/                # CSV files for all balance parameters
├── Packages/
├── ProjectSettings/
└── .claude/
    └── agents/
```

## Agent Roster

| Agent | File | Use When |
|-------|------|----------|
| **PM** | `.claude/agents/pm.md` | Planning sprints, breaking down features, tracking progress, prioritizing backlog |
| **Game Dev** | `.claude/agents/game-dev.md` | Writing C# gameplay code, Unity systems, ScriptableObjects, managers |
| **QA Tester** | `.claude/agents/qa-tester.md` | Writing/running tests, finding bugs, validating edge cases in idle math |
| **Balance Designer** | `.claude/agents/balance-designer.md` | Tuning economy numbers, prestige curves, tower stats, progression pacing |
| **Systems Architect** | `.claude/agents/systems-architect.md` | Designing architecture, data flow, save systems, Firebase integration |
| **Monetization** | `.claude/agents/monetization.md` | IAP design, ad placement, offer logic, ethical F2P monetization |
| **UI/UX** | `.claude/agents/ui-ux.md` | UI layout, UX flows, mobile touch patterns, accessibility |

## Balance Parameters

Every parameter relevant to game balance must be stored as a CSV file inside a `/Balance` folder at the project root. This includes but is not limited to:

- Zombie HP, speed, and Coin rewards per wave
- Tower costs, upgrade costs, damage, range, and fire rate
- Building Supplies/sec output per level and upgrade costs
- City gate HP and damage values
- Prestige token formula inputs and multiplier values
- Idle income caps and offline progress limits
- Wave scaling formulas and special wave triggers

**Rules:**
- No balance value is ever hardcoded in C# scripts
- Scripts read from the CSV at runtime (or on scene load)
- Any agent proposing or implementing a balance change must update the relevant CSV, not the script
- When a new system is created, the game-dev agent must create its corresponding CSV in `/Balance` before writing any code
- The balance-designer agent owns all CSV files in `/Balance`

## Conventions
- Use assembly definitions for each Scripts subfolder
- ScriptableObjects for all game data (tower stats, enemy waves, prestige tiers)
- Event-driven architecture — avoid tight coupling between systems
- BigInteger or double for large idle numbers (use a shared NumberFormatter utility)
- All time-based calculations must support offline progress
- Prefix interfaces with `I`, e.g. `IDamageable`
- One MonoBehaviour per file, filename matches class name

## External Service Setup Protocol

Before implementing any system that depends on an external service, the game-dev agent must stop and explicitly ask the user to confirm the service is configured. Do not write integration code assuming the service exists.

Services that require confirmation before coding:

- Unity Gaming Services (UGS)        → dashboard.unity3d.com
- Firebase                           → console.firebase.google.com
- Unity IAP                          → requires UGS + store setup
- AppLovin MAX                       → applovin.com/max
- AdMob                              → admob.google.com
- Google Play Console                → play.google.com/console
- App Store Connect                  → appstoreconnect.apple.com

When a task requires one of these services, the agent must:
1. Stop before writing any integration code
2. Tell the user exactly what needs to be set up
3. Provide the URL and the specific thing needed (API key, package name, bundle ID, etc.)
4. Wait for the user to confirm it is ready
5. Only then proceed with implementation

Never assume a service is configured. Always ask first.

## Unity Package Dependencies

Before implementing any system that requires a Unity package, the game-dev agent must stop and ask the user to install it first.

Never write code that imports a package that has not been confirmed as installed. A missing package will break the entire project compilation.

When a task requires a package, the agent must:
1. Stop before writing any code that imports it
2. Tell the user the exact package name and version needed
3. Provide the installation method:
   - Package Manager name (if Unity Registry)
   - Git URL (if GitHub)
   - Asset Store link (if paid/free asset)
4. Wait for user to confirm it is installed in Unity
5. Only then proceed with implementation

Packages likely needed for Dead City:

- Unity IAP                 → com.unity.purchasing
- Firebase Analytics        → via Google's unitypackage
- Firebase Crashlytics      → via Google's unitypackage
- AppLovin MAX SDK          → via their unitypackage
- TextMeshPro               → com.unity.textmeshpro
- Newtonsoft JSON           → com.unity.nuget.newtonsoft-json
- Unity Addressables        → com.unity.addressables
- DOTween                   → Asset Store (free)

This list is not exhaustive. Any new package dependency discovered during development must follow the same protocol.

## Current Status
**Day 0 — Greenfield project.** No game code written yet. Setting up workspace and agents.
