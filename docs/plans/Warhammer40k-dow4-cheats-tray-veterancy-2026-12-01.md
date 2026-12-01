# DoW4 Cheats round 2: research catalogue, tray, veterancy, XP, capture, vision

Date: 2026-12-01 · Tier T2 (4 files, UI + game memory, risk 1) · Branch `feat/liquid-glass-ui` (PR #1, push already authorized for this branch)

## Decisions

| Question                         | Answer                                                                    |
| -------------------------------- | ------------------------------------------------------------------------- |
| "draft images to research first" | Research every possible cheat first, document it, then build the top ones |
| Tray                             | Minimize button + tray icon; ✕ still exits and restores stats             |
| Veterancy                        | Both: instant veterancy and an XP multiplier                              |

ASSUMPTION: "top ones" = capture speed and vision range besides the two asked for — chose them because they use the proven BaseValue scaler and have clear in-game effects.
ASSUMPTION: release as v1.1.0 on the same branch — chose it because PR #1 is still open.

## As-designed

```ascii
 GlassWindow ─ header: [–] → TrayIcon (ZKidz mark; click = show, menu: Show / Exit)
     │         cards: Economy · Speed · Army (+ Instant veterancy, XP ×, Vision ×) · Map (+ Capture ×) · Rules
     ▼
 CheatWorker ─ 250 ms tick
     ▼
 CheatEngine ─┬─ existing cheats
              ├─ StatMultipliers: + XpAccumulationMultiplier, ConquerSpeed, VisionRange
              └─ VeterancyBooster (NEW): VeterancySystem → models; entity → slot from its ECS world;
                                          feed RequiredExperiencePerLevel[level] to your units
```

Parallel vs sequential: Phase 2 (engine) and Phase 3 (UI) touch different files and could run in parallel; 4 needs both; 5 needs 4.

## Phases

- [x] Phase 1 — Research catalogue `docs/research/dow4-cheat-catalogue-2026-12-01.md` (+ HTML twin).
      Verify: 73 stat components inventoried from the live mission with ownership counts.
- [x] Phase 2 — Engine: `VeterancyBooster.cs` (instant veterancy), XP / capture / vision in `StatMultipliers`, options in `CheatEngine`.
      Verify: live read shows your units' XP fed to thresholds and levels rising; scaled BaseValues; restore on close.
- [x] Phase 3 — UI: minimize button + tray icon (`TrayIcon.cs`), new rows in `MainWindow.xaml`, wiring in `App.cs`.
      Verify: `build.cmd` exits 0; – hides to tray, icon click restores, Exit restores stats.
- [x] Phase 4 — Verification: live run, screenshot, local MP4, dead-code check.
      Verify: each new cheat observed in live memory; window screenshot reviewed.
- [x] Phase 5 — Publish: commit + push to `feat/liquid-glass-ui`, update PR #1 body and README, release v1.1.0.
      Verify: PR #1 shows the new commits; release asset downloads.

## Estimate

|            | With Claude | Without Claude |
| ---------- | ----------- | -------------- |
| Phases 1–5 | ~1 h        | ~1.5 days      |
