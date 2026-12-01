# DoW4 Cheats: ZKidz Liquid Glass UI, population cap, public repo

Date: 2026-12-01 · Tier T2 (score 5: 4–6 files, 2 domains (UI + game memory), "redesign", risk 1 UI/logic)

## Decisions (from the question round)

| Question        | Answer                                                                                          |
| --------------- | ----------------------------------------------------------------------------------------------- |
| Design language | **Liquid Glass**, painted in the ZKidz screen theme (`zkidz-claude-team/assets/brand/BRAND.md`) |
| Repository      | **Public** GitHub repo under `theangeloumali`, pushed                                           |
| UI technology   | **WPF**, compiled with Windows' own `csc.exe` (code-only, no XAML build step)                   |
| Mock-up         | none, build directly and show screenshots                                                       |
| Added scope     | **Population / unit cap** cheat (user request mid-turn)                                         |

ASSUMPTION: repo name `dow4-cheats` — chose it because it says what the tool is and matches the exe.
ASSUMPTION: MIT license — chose it because the repo is public and the code is original.
ASSUMPTION: the compiled exe ships as a GitHub Release asset, not committed — keeps the repo source-only.
ASSUMPTION: UI/UX Pro Max's generated palette and fonts (navy/blue, Playfair/Karla) are overridden by ZKidz brand tokens; its Liquid Glass style rules are kept.

## Design system (ZKidz × Liquid Glass)

| Token  | Value                                                                             | Use                                                         |
| ------ | --------------------------------------------------------------------------------- | ----------------------------------------------------------- |
| ground | `#0c1117` @ 72% over acrylic                                                      | window material                                             |
| raised | `#121922` @ 80%                                                                   | cards                                                       |
| rule   | `#243140`                                                                         | hairlines, card borders                                     |
| copy   | `#ece7de`                                                                         | headings, labels (contrast ≥ 12:1 on ground)                |
| quiet  | `#95a3b3`                                                                         | secondary text (≥ 6:1 on ground)                            |
| steel  | `#8ea9c4`                                                                         | switch on-track, focus ring, working accent                 |
| gold   | `#d5b13a`                                                                         | one accent: the "active" status dot / logo; never a surface |
| type   | Archivo → Segoe UI Variable fallback; JetBrains Mono → Consolas for numbers       |                                                             |
| motion | arrive `0.16,1,0.3,1` 320 ms; switch thumb 160 ms; respects "show animations" off |                                                             |

Liquid Glass rules applied: glass only on chrome (window, cards), content opaque enough for 4.5:1; real Windows 11 acrylic backdrop via DWM; **opaque fallback** when Windows transparency effects are off; visible keyboard focus on every control; no emoji icons (vector glyphs).

## Architecture

```ascii
 ┌──────────────────────────── DoW4 Cheats.exe (WPF, x64) ─────────────────────────────┐
 │                                                                                     │
 │  GlassWindow ──── DWM acrylic + rounded corners ── opaque fallback                  │
 │     │                                                                               │
 │     ├─ Header: ZKidz mark · "DoW4 Cheats" · status pill (gold dot = active)         │
 │     ├─ Cards: Economy │ Speed │ Army │ Rules  ── ToggleRow(label, hint, switch)     │
 │     ├─ Amount stepper (Requisition/Power) · Population cap stepper                  │
 │     └─ Footer: "finished instantly" counters · Rescan button                        │
 │            ▲ options (thread-safe)          │ report (Dispatcher)                   │
 │            │                                ▼                                       │
 │  CheatWorker (background thread, 250 ms tick, 90 s rescan)                          │
 │            │                                                                        │
 │  CheatEngine ── human slot (Operator) ── Resource/Production/Research/Upgrade/      │
 │            │                              Structure systems + NEW population cap    │
 │  Il2Cpp ── metadata names → classes → fields → live objects                         │
 │  GameMemory ── Read/WriteProcessMemory, parallel heap scan                          │
 └──────────────────────────────────────┬──────────────────────────────────────────────┘
                                        ▼
                               DawnOfWar4.exe (single-player)
```

Parallel vs sequential: Phase 2 (population cap, engine) and Phase 3 (WPF UI) touch different files and can run in parallel; Phase 1 must come first (repo), Phase 4 needs 2+3, Phase 5 needs 4.

## Phases

- [ ] Phase 1 — Repo bootstrap: `git init`, `.gitignore` (exe, obj, recordings), MIT `LICENSE`, `build.cmd`, `assets/zkidz-mark.png`, first commit; identity check (`theangeloumali`).
      Verify: `git log --format='%an <%ae>'` shows only Angelo; `build.cmd` exits 0.
- [ ] Phase 2 — Population cap: find the per-slot population resource/limit live, add "Raise population cap" (+ amount) to `CheatEngine`, verify in a match.
      Verify: HUD population cap shows the new value and a squad trains past the old cap.
- [ ] Phase 3 — Liquid Glass WPF UI: `src/ui/GlassWindow.cs`, `Theme.cs`, `ToggleRow.cs`, `NumberStepper.cs`, `CheatWorker.cs`; acrylic + fallback; keyboard focus; ZKidz tokens; remove WinForms `CheatWindow.cs`.
      Verify: `build.cmd` exits 0; window renders over the game at 100% and 150% scaling; Tab reaches every control.
- [ ] Phase 4 — Verification: live run in a skirmish (every cheat), contrast spot-check, simplify + code review, dead-code scan, 10 s MP4 demo (local only, untracked).
      Verify: each cheat observed on the HUD/queue; review findings fixed.
- [ ] Phase 5 — Publish: README (screenshots, usage, safety note), push to public GitHub repo `dow4-cheats`, Release `v1.0.0` with the zipped exe.
      Verify: `gh repo view theangeloumali/dow4-cheats` public; release asset downloads and runs.

## Estimate

|            | With Claude | Without Claude                                      |
| ---------- | ----------- | --------------------------------------------------- |
| Phases 1–5 | ~2.5 h      | ~3 days (IL2CPP reverse engineering + WPF glass UI) |

## Risks

- Acrylic over an exclusive-fullscreen game isn't visible; the game runs borderless here, which works. Fallback is the opaque theme.
- Population cap may be computed each tick from buildings; if so the cheat writes the limit every tick (same as resources).
- Public repo: contains no game files, no secrets, no client data.
