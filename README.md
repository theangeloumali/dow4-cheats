# DoW4 Cheats

A single-player cheat panel for **Warhammer 40,000: Dawn of War IV**, in the ZKidz Dev Liquid Glass style. Double-click the exe, tick what you want, keep playing. It only ever touches **your** army.

<img src="docs/screenshot.png" alt="DoW4 Cheats window over the game: Economy, Speed, Army and Rules cards with toggle switches and sliders" width="360">

## Cheats

| Cheat                                         | Default    | What it does                                                                  |
| --------------------------------------------- | ---------- | ----------------------------------------------------------------------------- |
| Infinite Requisition & Power                  | on, 50,000 | Refills your wallet when either drops below half the amount                   |
| No unit upkeep · No resource taxes            | on         | Turns both off for your slot                                                  |
| Instant unit training                         | on         | Your production queue finishes at once                                        |
| Instant construction                          | on         | Your buildings complete as soon as they're placed                             |
| Instant research · Instant upgrades & wargear | on         | Completes them immediately                                                    |
| Instant ability cooldowns                     | on         | Your abilities' cooldown drops to 0                                           |
| Raise population cap                          | on, 500    | Lifts the normal 200 unit cap (200–2,000)                                     |
| Damage dealt                                  | off (1×)   | Multiplies your weapons' damage, up to 10×                                    |
| Defense                                       | off (1×)   | Your units take 1/N damage, up to 10×                                         |
| Unlock everything                             | off        | Experimental: the game's own "ignore requirements" switches; not verified yet |

The **–** button hides the window to a tray icon while the cheats keep running; click the icon to bring it back. Closing the window (✕ or the tray menu's Exit) puts damage, defense, cooldowns, XP, capture and vision back to normal. New matches are picked up automatically; **Rescan now** forces it.

**Single-player and skirmish vs AI only.** Don't use it in multiplayer.

## Download

Grab `DoW4-Cheats.zip` from [Releases](../../releases), unzip, run `DoW4 Cheats.exe`. Windows 10/11 with .NET Framework 4.8 (built in). The glass backdrop needs Windows 11 22H2+; otherwise the window is opaque.

## Build

Uses the C# compiler that ships with Windows; nothing to install:

```bat
build.cmd
```

Every cheat the game data supports, including ones not built yet, is listed in [docs/research/dow4-cheat-catalogue-2026-12-01.md](docs/research/dow4-cheat-catalogue-2026-12-01.md).

## How it works

The game is Unity 6 IL2CPP with no anti-cheat. The app reads it from outside the process:

1. **Classes by name**: the IL2CPP metadata file is mapped into memory, so a class name's address is `metadata base + file offset`; any `Il2CppClass` whose name pointer equals it is that class. Field names and offsets come from the class's own field table, so patches that move fields don't break it.
2. **Live objects**: one parallel heap pass finds `ResourceSystem`, `ProductionSystem`, `ResearchSystem`, `UpgradeSystem`, `StructureSystem`, `BattleSlot` and the HypEcs `Archetypes` worlds.
3. **Your army**: the `BattleSlot` run by a human `Operator` (AI slots use `AIOperator`). Every object's class is re-checked right before each write, so leftovers from earlier matches are skipped.
4. **Combat stats** (damage, defense, cooldowns) are HypEcs components; the app scales their `BaseValue` for rows owned by your slot and the game recalculates the rest. Originals are kept per world and entity, so changing a multiplier never compounds.

```
src/
  GameMemory.cs        process memory + IL2CPP class/field/object lookup
  CheatEngine.cs       finds your slot, applies economy/speed/population cheats
  StatMultipliers.cs   damage, defense, cooldown, XP, capture and vision scaling on ECS components
  VeterancyBooster.cs  instant veterancy (feeds next-level XP; the game ranks units up)
  ui/                  WPF Liquid Glass window (loose XAML), worker thread, acrylic backdrop
```

## Credits

Built by ZKidz Dev LLC. Not affiliated with Relic, King Art, SEGA or Games Workshop. MIT licensed.
