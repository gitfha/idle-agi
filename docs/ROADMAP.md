# Idle AGI — Roadmap

Built from the [Game Design Document](GameDesignDocument.pdf) (GDD). The milestones follow the GDD's
own milestones, split into steps that can each be built, tested and played on their own.
How the code is organised is in [ARCHITECTURE.md](ARCHITECTURE.md).

Legend: ✅ done · 🔜 next · ⬜ planned

---

## Milestone 1 — Prototype *(GDD: ~4 weeks)*
**Goal:** answer "is tapping and buying fun on its own?" with placeholder art.

| # | Step | Status |
|---|------|--------|
| 1.1 | **Foundation.** Project layout and assemblies, pure-C# simulation core, cost curve, number formatting (SI FLOP units, scientific toggle), Intelligence (GDD: Capability) and eras, offline progress, save/load with backup, unit tests, CI, temporary debug HUD | ✅ |
| 1.2 | **Verify in Unity.** Project recreated from the Universal 2D template; tests pass and Play works in Unity | ✅ |
| 1.3 | **Real UI shell.** UI Toolkit screen on a 360×640 canvas with whole-number scaling, the 5 layout zones from the GDD (top bar, diorama placeholder, model, bottom sheet that expands, tab bar), Hardware and Research tabs, buy ×1/×10/×max, offline popup, menu with scientific toggle and dev tools. Replaced `DebugHud` | ✅ |
| 1.4 | **Game feel.** Floating "+FLOP" numbers, pixel burst on tap, counter punch, purchase flash, new-era banner, long-press tooltips, generated placeholder sounds, Android haptics, sound and vibration toggles. Core raises `Purchased` / `EraReached` events | ✅ |
| 1.5 | **Balance simulator.** Headless console tool in `Tools/` that plays the Core with a bot and reports time-to-era, so balancing uses numbers, not guesses. Also decide whether Intelligence should feed back early (e.g. boost research or taps) or only from Era 4 as in the GDD | 🔜 |
| 1.6 | **Prototype playtest** on a real phone (Android dev build first) | ⬜ |

## Milestone 2 — Vertical slice: Eras 0–2 *(GDD: ~8 weeks)*
| # | Step |
|---|------|
| 2.1 | **Modifier system.** One generic way to express "×2 GPUs", "+1% of Compute/s per tap" and timed buffs. Upgrades, breakthroughs, arXiv drops and Legacy perks all build on it |
| 2.2 | **Upgrades** (CUDA, Mixed Precision, …) with long-press explainers |
| 2.3 | **Breakthroughs.** Per-era tech tree bought with Research, "Eureka!" animation, breakthrough card (REAL/SPECULATIVE tag), saved to the Archive |
| 2.4 | **Era transitions.** Lab look, model sprite and unlocks change per era |
| 2.5 | **arXiv drops.** Timed spawns, 8 s tap window, weighted random table, temporary buffs, AI Winter event |
| 2.6 | **Real-world milestone toasts** ("more compute than the GPT-3 run") |
| 2.7 | **Localization foundation.** Unity Localization package; content ids double as string keys; English + German |
| 2.8 | **Final art and audio layer 1** for Eras 0–2 |

## Milestone 3 — Alpha: the whole game *(GDD: ~12 weeks)*
| # | Step |
|---|------|
| 3.1 | Eras 3–6 content: generators, researchers, upgrades, breakthroughs |
| 3.2 | **Alignment and the Gap meter.** Hidden or fuzzy until Interpretability; green/amber/red |
| 3.3 | **Safety tab.** Projects and the Safety Allocation slider |
| 3.4 | **Incidents.** Timed rolls on amber/red, pay-or-ignore choices, capped at ~2 min of lost income |
| 3.5 | **AI researchers and RSI.** Output scales with Intelligence / Intelligence² |
| 3.6 | **Auto-buy agent.** Model purchase log, Human-in-the-loop toggle, Pause button, "Human contribution: 0.0003%" |
| 3.7 | **Rival lab** progress bar and Coordination Treaty |
| 3.8 | **Endings and postcards** (Flourishing, Optimizer, Second Place, The Pause) |
| 3.9 | **Prestige.** Legacy, perk tree, Alignment Head Start, challenge runs |
| 3.10 | **Archive tab and glossary** (GDD: Codex) |

## Milestone 4 — Beta / soft launch *(GDD: ~6 weeks)*
- Balancing with the simulator plus analytics (privacy-respecting)
- Expert fact-check of every card and Archive entry
- Legal review of all names and real-world references (see naming rule)
- Accessibility: reduced flicker/glitch option, colorblind icons on the Gap meter
- Cloud save (Game Center / Google Play Games), opt-in notifications (max 1/day)
- Ethical monetisation: rewarded ads with daily caps, Supporter Pack, cosmetics. Never selling Alignment
- Achievements (~80), daily arXiv digest, weekly challenge seed
- Performance: 30 fps background cap, low-power mode, <150 MB install
- iOS haptics via a small native plugin (UIImpactFeedbackGenerator); Android already works
- Soft launch in 1–2 markets

## Milestone 5 — Launch
Global release on iOS and Android.

---

## Decisions log
| Decision | Why |
|---|---|
| **No brand or product names in game text.** The GDD's "Codex" tab is the **Archive**. Technique and paper names (backpropagation, transformers, AlexNet, FlashAttention) are fine pending the legal review | Avoids trademark trouble. See the naming table below for replacements |
| **"Capability" is called Intelligence** and sits at the centre of the screen, with a bar to the next era and the compute needed for the next point. The GDD's "Capability" means Intelligence everywhere | The game is about making the AI smarter. Compute is the means, Intelligence the goal, so the goal should be the most prominent number. Showing "next point needs X more training" makes the scaling law tangible |
| **Unity 6 (6000.6) instead of Godot** (the GDD suggests Godot) | The team's chosen engine. Pixel-perfect scaling comes from URP's Pixel Perfect Camera |
| **Game rules in a pure C# assembly** (`IdleAGI.Core`, no UnityEngine) | Testable in milliseconds, runs in CI without a Unity license, enables the headless balance simulator, and keeps rules out of MonoBehaviours |
| **`double` for all currencies** | Max ≈ 1.8×10³⁰⁸. The GDD's largest named unit (Matrioshka) is far below that. Revisit only if prestige multipliers push past ~10³⁰⁰ |
| **Content defined in C# catalogs** (for now) | Diffable, reviewable in PRs, validated by tests, and editable without the Unity editor. Revisit ScriptableObjects or JSON if a non-programmer needs to edit balance in-editor |
| **Saves are versioned JSON DTOs** with temp-file write plus backup | Survives crashes mid-write. Old saves are migrated forward, never broken |
| **Values display truncated, never rounded up** | The player never sees "2.00k" while holding 1,999 |
| **UI Toolkit** (not uGUI) for all UI | Flexbox layout and USS styling suit a list-heavy idle game. UXML can be edited in UI Builder. Updates are cheap (labels change only when the text changes) |
| **UI built at runtime**: PanelSettings created in code, layout loaded from `Resources` | No scene or prefab wiring, so it works in any scene and can be edited from cloud sessions. Revisit Addressables if asset count grows |
| **No scene required**: `GameBootstrap` spawns itself | Fewer hand-edited YAML scenes. A real scene comes when the pixel-art diorama needs a camera setup |
| **Sound effects generated in code** (`SfxSynth`) for now | Instant placeholders with no binary assets; swapped for the composer's sounds with the final audio pass |
| **Display preferences in PlayerPrefs**, not the save | They belong to the device and must survive resets and prestige |

## Naming rule: replacements for brand names in the GDD
Planned content that uses a company's product or trademark gets a generic name. Proposals, to confirm when each item is built:

| GDD name | Owner | Use instead | Built |
|---|---|---|---|
| Codex (tab) | OpenAI product | **Archive** | ✅ |
| TPU Pod | Google | **Tensor Pod** (id stays `hw.tpu_pod`) | ✅ |
| NVLink (flavour text) | NVIDIA | "fast interconnects" | ✅ |
| CUDA (upgrade) | NVIDIA | **GPU Programming** | ⬜ |
| Tensor Cores (upgrade) | NVIDIA | **Matrix Units** | ⬜ |
| AlphaGo (breakthrough) | Google DeepMind | **Superhuman Go** | ⬜ |
| AlphaFold (breakthrough) | Google DeepMind | **Protein Folding** | ⬜ |
| Constitutional AI (breakthrough) | Anthropic term | **Principle-Based Training** | ⬜ |
| GPT-3 (milestone toast) | OpenAI | "a famous 2020 language model's training run" | ⬜ |

## Open questions
From the GDD (still open) plus ones found while building:
- [ ] **Researcher costs** are not in the GDD. Assumed: paid in **Compute**, with placeholder prices. Confirm currency and numbers
- [ ] **Intelligence scale k** is set to 2.5 (Era 1 ≈ 10⁴ FLOP, Era 2 ≈ 10¹⁰ FLOP). Needs the balance simulator
- [ ] **Perceptron breakthrough "unlocks taps ×2"**: tapping currently works from the start. Is that the intent?
- [ ] Should the Alignment Gap stay hidden until Interpretability?
- [ ] How punishing should incidents be?
- [ ] One rival lab or several with personalities?
- [ ] Is auto-buy fun or frustrating? (playtest)
- [ ] Who reviews the breakthrough and incident texts?
- [ ] Can the Archive mention real models and labs in historical text (e.g. "a 2020 language model" vs. naming it)? Legal check
- [ ] Steam/web port: does the portrait layout adapt?
