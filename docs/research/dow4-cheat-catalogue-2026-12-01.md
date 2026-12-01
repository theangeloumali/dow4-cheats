# DoW4 cheat catalogue — what the game can support

Date: 2026-12-01 · Source: live reads of Dawn of War IV build 6938.118397 (Unity 6000.3, IL2CPP) during a campaign mission and two skirmishes.

## How cheats reach the game

```ascii
 game data kind                 how we change it                       targets only you?
 ─────────────────────────────  ─────────────────────────────────────  ─────────────────────────────
 managed objects                write the field each tick              yes: BattleSlotId / slot key
   wallet, queues, research,    (ResourceSystem, ProductionSystem,
   upgrades, buildings, slot    ResearchSystem, UpgradeSystem,
   switches                     StructureSystem, BattleSlot)
 HypEcs stat components         scale BaseValue; the game recomputes   yes: BattleSlotComponent
   (73 kinds, below)            Value every tick                       in the same table row
 per-type config                don't: shared with the AI              no
   (VeterancySimulationData,
   unit costs, XP tables)
 dev API / dev hotkeys          -debugport HTTP; F4/F11/F2             API has no gameplay cheats;
                                                                       hotkeys disabled in retail
```

Rule that came out of testing: modifier slots and `Value` are recomputed every tick, so only `BaseValue` writes stick. Worlds left over from earlier matches stay in memory and reuse entity ids, so anything remembered is keyed by world.

## Catalogue

Status: **Shipped** = in v1.0.0 and verified live · **This round** = being built now · **Feasible** = data found, mechanism proven on a sibling stat, not built · **Needs test** = data found, semantics unclear · **Hard** = no clean handle found.

### Economy

| Cheat                                      | Game data                                               | Mechanism         | Only you                          | Status                                           |
| ------------------------------------------ | ------------------------------------------------------- | ----------------- | --------------------------------- | ------------------------------------------------ |
| Infinite Requisition & Power               | `BattleSlotResources[slot]._resources[0,1].Balance`     | refill below half | yes                               | Shipped                                          |
| No upkeep / no taxes                       | `BattleSlot.EnableUnitUpkeep`, `PayResourceTaxes`       | clear flags       | yes                               | Shipped                                          |
| Population cap                             | `_resources[2].Limit`                                   | raise limit       | yes                               | Shipped                                          |
| Income multiplier                          | `IncomeContributionMultiplier` (3 entities: generators) | scale BaseValue   | yes                               | Feasible                                         |
| Infinite command points / stratagem charge | `_resources[6].Balance` (≈27–29 live)                   | refill            | yes                               | Needs test (which counter it drives)             |
| Cheaper units                              | `BuildCost` (86), `BuildCostMultiplier`                 | scale BaseValue   | partly (cost rows mostly unowned) | Needs test; infinite resources already covers it |

### Speed

| Cheat                       | Game data                                    | Mechanism             | Only you | Status                                              |
| --------------------------- | -------------------------------------------- | --------------------- | -------- | --------------------------------------------------- |
| Instant training            | `ProductionProgressModel.ProductionProgress` | set to target         | yes      | Shipped                                             |
| Instant construction        | `StructureSharedState.PointsToAddNextTick`   | push remaining points | yes      | Shipped                                             |
| Instant research / upgrades | `Research/UpgradeProgressModel.Progress`     | set to time           | yes      | Shipped                                             |
| Instant ability cooldowns   | `MaxCooldown` (59)                           | BaseValue → 0         | yes      | Shipped (values verified; in-hand feel unconfirmed) |
| Faster capture              | `ConquerSpeed` (10)                          | scale BaseValue       | yes      | This round                                          |
| Faster reserve deploy       | `ReservePreparationTime` (5, 30 s)           | scale BaseValue       | yes      | Feasible                                            |
| Faster reinforcement        | `Reinforcement` (14)                         | scale BaseValue       | yes      | Needs test                                          |

### Army

| Cheat                                       | Game data                                                                            | Mechanism                                                          | Only you                                           | Status                                                   |
| ------------------------------------------- | ------------------------------------------------------------------------------------ | ------------------------------------------------------------------ | -------------------------------------------------- | -------------------------------------------------------- |
| Damage multiplier                           | `Damage` (69, weapons)                                                               | scale BaseValue                                                    | yes                                                | Shipped                                                  |
| Defense multiplier                          | `IncomingDamageMultiplier` (24)                                                      | BaseValue ÷ N                                                      | yes                                                | Shipped                                                  |
| **Instant veterancy**                       | `VeterancyModel.AccumulatedExperience` vs config `RequiredExperiencePerLevel[level]` | feed next-level XP each tick; the game levels up and applies buffs | yes (entity → slot via the system's own ECS world) | This round                                               |
| **XP multiplier**                           | `XpAccumulationMultiplier` (14)                                                      | scale BaseValue                                                    | yes                                                | This round                                               |
| Vision range                                | `VisionRange` (36, ≈55 m)                                                            | scale BaseValue                                                    | yes                                                | This round                                               |
| Attack range                                | `AttackRange` (14), `MaxRange` (87)                                                  | scale BaseValue                                                    | yes                                                | Feasible (may change AI-facing behaviour of your units)  |
| Accuracy                                    | `AccuracyMultiplier` (80)                                                            | scale BaseValue                                                    | yes                                                | Feasible                                                 |
| Fire rate                                   | `FiringRate` (84, base 1)                                                            | scale BaseValue                                                    | yes                                                | Needs test (rate vs interval)                            |
| Armor                                       | `Armor` (185)                                                                        | scale BaseValue                                                    | yes                                                | Feasible                                                 |
| Max health / god mode                       | `Health._baseMax`, `Current`                                                         | raise max / refill current                                         | yes                                                | Feasible (different struct; refill is simplest god mode) |
| Healing                                     | `HealSpeedMultiplier`, `HealAmountMultiplier` (14)                                   | scale BaseValue                                                    | yes                                                | Feasible                                                 |
| Invulnerability saves                       | `InvulnerabilitySave` (14)                                                           | raise BaseValue                                                    | yes                                                | Needs test                                               |
| Longer retreat immunity / no forced retreat | `ForcedRetreatTime` (14, 30 s)                                                       | scale BaseValue                                                    | yes                                                | Needs test                                               |

### Map and rules

| Cheat                                        | Game data                                                            | Mechanism                   | Only you | Status                                                                     |
| -------------------------------------------- | -------------------------------------------------------------------- | --------------------------- | -------- | -------------------------------------------------------------------------- |
| Unlock everything                            | `BattleSlot.RemoveProductionRequirements`, `Ignore…Conditions…`      | set flags                   | yes      | Shipped, unverified                                                        |
| Reveal map                                   | `ScenarioModifiersConfig.FogOfWarEnabled`, `ToggleFogOfWar` messages | flag is read at match start | global   | Hard (needs a message the sim accepts)                                     |
| Infinite heroes / revive                     | `HeroesValue`, `SelectedHeroReviveOption`                            | config at start             | —        | Hard                                                                       |
| Skirmish modifiers mid-match                 | `ScenarioModifiersConfig` per slot                                   | read at match start         | yes      | Hard                                                                       |
| Developer tools (F4 editor, god mode hotkey) | `DebugInputMode`, `ToggleScriptingEditor`                            | gated in retail build       | —        | Hard (needs code injection; 241 `il2cpp_*` exports make it possible later) |

## Recommendation

Built this round (cheap, same proven mechanism, clear benefit): **instant veterancy, XP multiplier, faster capture, vision range**, plus the requested **minimize to tray**.
Next candidates, in order: accuracy, armor, attack range, god-mode health refill, income multiplier, command points (after a test that confirms which counter key 6 drives).
