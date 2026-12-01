# Dawn of War IV cheats

Double-click **`DoW4 Cheats.exe`** (before or during a match). A small window opens on the right edge of the screen. Tick what you want; it applies to **your army only**, four times a second, and never touches AI players.

| Cheat                                  | Default           | How it works                                                         |
| -------------------------------------- | ----------------- | -------------------------------------------------------------------- |
| Infinite Requisition & Power           | on (50,000)       | Refills your wallet when either drops below half                     |
| Instant unit training                  | on                | Completes your production queue items                                |
| Instant building construction          | on                | Pushes your construction sites through every phase                   |
| Instant research                       | on                | Completes your research                                              |
| Instant upgrades / wargear             | on                | Completes your upgrades                                              |
| No unit upkeep                         | on                | Turns off upkeep for your slot                                       |
| No resource taxes                      | on                | Turns off taxes for your slot                                        |
| Unlock all units, buildings & research | off, experimental | Sets the game's own "ignore requirements" switches; not verified yet |

Free units: covered by infinite resources, so there's no separate "zero cost" switch.

The first scan takes a few seconds. The app rescans every 90 s to pick up a new match; press **Rescan now** right after a match starts to skip the wait.
Single-player / skirmish vs AI only. Don't use it in multiplayer.

## How it works

It reads the game's IL2CPP runtime from outside the process: it finds classes by name through the metadata file mapped in memory, reads their field tables, then locates the live `ResourceSystem`, `ProductionSystem`, `ResearchSystem`, `UpgradeSystem`, `StructureSystem` and `BattleSlot` objects.
Your slot is the `BattleSlot` run by a human `Operator` (AI slots use `AIOperator`). Every object is re-checked by class name right before each write, so leftovers from earlier matches are skipped or harmless.
Field names are looked up at runtime, so small game patches that move fields around shouldn't break it. A patch that renames these classes would.

Source: `src/`. Rebuild with the C# compiler that ships with Windows:

```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /optimize /platform:x64 /target:winexe /out:"DoW4 Cheats.exe" src\GameMemory.cs src\CheatEngine.cs src\CheatWindow.cs
```

## What else is possible (mapped, not built yet)

| Idea                          | What the game has                                                                      | Effort                          |
| ----------------------------- | -------------------------------------------------------------------------------------- | ------------------------------- |
| Population / unit cap         | per-slot resource 2 with a `Limit` field; `ScenarioModifiersConfig.PopulationCapValue` | medium, needs a test            |
| God mode / damage taken       | unit health lives in ECS components (`HealthComponentData`), not managed objects       | high                            |
| Ability / stratagem cooldowns | `AbilityCooldownSpeedMultiplier` buffs, `ReduceAbilityCooldown` actions                | medium                          |
| Reveal map                    | `BattleSlot` / `ScenarioModifiersConfig.FogOfWarEnabled`, `ToggleFogOfWar` messages    | medium                          |
| Faster capture of points      | `ConquerSpeedMultiplier` per entity                                                    | medium                          |
| Skirmish modifiers mid-match  | `ScenarioModifiersConfig` per slot (pop cap, damage dealt/received, HP)                | likely read only at match start |

## Other findings

- No anti-cheat. Unity 6 (6000.3.23f1), IL2CPP, metadata v39. Cpp2IL can't load this build yet, so BepInEx/MelonLoader likely won't work.
- `-debug -debugport <port>` starts a dev HTTP API (`POST /ExecuteDevCommand/` with `{"Command":"GetDebugCommands"}`). It has perf/test/scenario commands, none for resources, and listens on all network interfaces.
- Developer hotkeys (F4 editor with an "Add Resource" window, F11 debug menu, F2 god mode) exist but are disabled in the retail build.
