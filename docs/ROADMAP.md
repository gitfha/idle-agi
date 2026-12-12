# Idle AGI — Roadmap

Built from the [Game Design Document](GameDesignDocument.pdf) (GDD) and the newer
[Design v2](DESIGN.md), which wins where they differ (benchmarks, Funding, minigames, new screen layout).
Steps are small enough to be built, tested and played on their own.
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
| 1.5 | **Balance simulator.** Headless console tool in `Tools/` that plays the Core with a bot and reports time-to-era, so balancing uses numbers, not guesses. Also decide whether Intelligence should feed back early (e.g. boost research or taps) or only from Era 4 as in the GDD. See findings below | ✅ |
| 1.6 | **Prototype playtest** on a real phone (Android dev build first) | ⬜ |

### Balance findings (step 1.5)
Full numbers: [balance/REPORT.md](balance/REPORT.md). Regenerate after any balance change.
1. **Progress stalls once the last available hardware tier is owned.** Income then grows only
   linearly, and Intelligence (a log of total compute) nearly stops: about +2 points from day 7 to
   day 30, whatever k is. Settings only move the eras earlier or later. **The fix is
   exponential income growth from multipliers (upgrades, breakthroughs: steps 2.1–2.3)**,
   plus enough tiers per era.
2. **Era-gated hardware makes the stall worse**: Era 2 hardware needs Era 2, which needs that hardware's
   income. Breakthroughs must bridge each era, or the next era's first tier should unlock a bit early.
3. **Taps matter only at the start**: 82% of income in minute 1, 6% at 15 min, under 1.5% after 30 min.
   The GDD's Data Pipeline upgrade (+1% of Compute/s per tap) is what keeps taps relevant. Build it with the first upgrades.
4. **Research has no use yet** (no breakthroughs), so researchers are dead purchases in the prototype.
5. **Intelligence feedback (point 4): not early.** A feedback loop of Intelligence into income gives only
   polynomial growth (it does not fix finding 1). It is also the RSI moment of Era 4, and using it early
   would spoil that. Keep it for Era 4 as the GDD says.
6. **k set to 3.5 (provisional)**: Era 1 after ~1.5–2 min played, Era 2 after ~6 h (engaged) to
   ~12 h (casual) since install. Re-tune once breakthroughs exist; targets: first breakthrough < 60 s,
   Era 3 in 2–3 days.

### Balance findings (upgrades, steps 2.1–2.2)
With 26 upgrades (18 hardware, 8 techniques) the bot reaches, compared with step 1.5:
- **Active (2 h sitting):** Era 2 after 23 min played (before: not reached in 2 h). Compute/s at 2 h: 2.4 MFLOP/s (before: 1.8 kFLOP/s).
- **Engaged / casual:** Era 2 after 3 h / 9 h since install (before: 6 h / 12 h). Era 3 around day 25–27 (before: never).
- **Taps:** the Data Pipeline keeps them at 3–7% of income for an active player (before: under 1.5%).

What this shows:
1. **The upgrade supply runs out fast.** An active player owns all 26 after about 1 h; then the stall
   from finding 1 returns. Breakthroughs (2.3) and more upgrade thresholds (50, 100 owned) are the next lever.
2. **Research piles up** once the 8 technique upgrades are bought (about 3,000 RP/s by day 30 with nothing to spend it on).
   Breakthroughs are the Research sink.

### Balance findings (Funding, step 2.4)
Investor income is `$1/s × 1.4^Intelligence`, plus $15 seed money. Tried growth 1.3, 1.35 and 1.4 and base 0.5–2:
1.4 keeps the pacing of the upgrades step (Era 1 after 1.3–2.2 min, Era 2 after 26 min active and 3–6 h
for regular players, Era 3 around day 27–29). Lower growth slows the active player down (Era 2 after 45 min at 1.3).
Funding grows to millions per second by day 30 because the content runs out (same stall as before): more
tiers, breakthroughs and product revenue will need Funding sinks.

### Balance findings (benchmarks, step 2.7)
Products add their bonus on top of investor income; Coding, Maths and Science multiply Research.
Era 2 now comes after 23.5 min for an active player (26 min before), Era 3 around day 25–27 (27–29 before).
By day 30: Vision & Art saturates 4 of 5 benchmarks (+80% Funding), Writing 3.3 (+131%), Coding 2.8 (+70% Research);
Maths and Science have barely started (Era 3 arrives late) and Agents is still locked. Without RL every player ends up with
the same profile; RL (2.9) is what makes it a choice.

### Balance findings (paper drops, step 2.8)
The bot taps every paper while it plays: 45 papers in the active 2 h, ~550 in 30 days (engaged), ~200 (casual).
Effect is small on purpose for now: Era 2 after 21 min active (23.5 before); later eras unchanged. Papers are a
"nice surprise", not a requirement; combos and stronger buffs come with the late game (3.7).

### Balance findings (RL and the first minigame, step 2.9)
RL compute gives each open domain about +4 skill by day 30 at even focus (2 per 10× RL compute, split three ways);
taking 20% of hardware output for RL barely changes pacing (Era 3 on day 24.4 engaged, 26.5 casual).
A first, uncapped minigame reward (0.4 skill per run) let the engaged bot (one run per session, always fresh) saturate
Writing with +95 skill; hence the **practice limit**. Now: active 2 h = 20 runs, +6.0 Writing (limit 7.5);
engaged 30 days = 298 runs, Writing at its limit (+14.2), Chat product +175% Funding vs. +142% for casual players
who never play. Minigames give a clear edge without making idle players hopeless; tune after playtests.

### Balance findings (story and rival events, step 2.10)
Story choices (the bot always takes the first) bring Era 2 forward to 18.6 min active (21 before); later eras unchanged.
Rival events: active 2 h sees 4, engaged 43 in 30 days, casual 16. With timers on wall-clock time, rivals faded while
session players were away, so both versions felt the same; timers now run on play time only, and rivals neither
count down nor lower income offline. In the catch-up version, the skill path works while skill still grows
(active player: 2 of 4 beaten), but in the long Era 2 plateau (days 1–24) skill hardly moves, so even a 0.5-point
lead cannot be closed; the counter-launch (2 min of Funding income) is the way out there, and a Funding sink.
Both versions cost session players about 5 min of −20–25% Funding per event. The plateau itself is the real problem
(see 2.7): more Era 2 content will make the catch-up's skill path matter. Decide the version after playtests.

### Balance findings (breakthroughs, step 2.11)
Breakthroughs fix most of the Era 2 plateau: Era 3 now comes after 36 h for the engaged player and 2 days for the
casual one (before: day 24–26; target 2–3 days). Active: Era 1 at 49 s, Era 2 at 13.5 min (18.6 before), first
breakthrough (Perceptron, 25 RP) at about 1 min (target under 60 s). The first costs (about ×5 per step) gave Era 3 at
4.5 h engaged, so costs now rise about ×10 per step. Intelligence multipliers feed back through investor income
(1.4^Intelligence), so Era 3 timing barely depends on the Era 2 costs; the last Era 2 breakthrough (Protein Folding)
comes on day 13 engaged, after Era 3, and keeps Research useful for the plateau's end.

### Lab and pacing update (step 2.12)
The bot now waits for Upgrades and Research to unlock. With these gates, the original 25 RP
Perceptron took 84 s of active play. At 5 RP it takes 51 s active, 56 s engaged and about 72 s casual.
Era 3 still arrives at 36 h engaged and two days casual. See the [current report](balance/REPORT.md).

The Lab changes with purchases, breakthroughs and training focus. Shop previews show the output gain
and estimated wait. Benchmarks compare visits, Training shows the economic effects, and the Archive
shares illustrations with the discovery cards. Check portrait layout, tap feedback and transitions in Unity.
The bot now focuses training enough to clear catch-up penalties before its five-minute counter-launch
decision. Playtest whether paying for instant relief is still appealing.

## Milestone 2 — Vertical slice: Eras 0–2, re-planned for Design v2
**Goal:** the new lab loop is fun for the first few hours: Funding, the new screens, the first benchmarks,
RL and one minigame, buffs and story events.

| # | Step | Status |
|---|------|--------|
| 2.1 | **Modifier system.** One generic way to express "×2 GPUs", "+1% of Compute/s per tap" and timed buffs. *Done for permanent effects (`Modifiers`); timed buffs come with 2.8* | ✅ |
| 2.2 | **Upgrades** with long-press explainers, unlock thresholds, save version 2. Also: softer, throttled tap sound | ✅ |
| 2.3 | **Design v2** ([DESIGN.md](DESIGN.md)): lab story, benchmarks and jagged frontier, RL minigames, Funding, tapping arc, progressive disclosure, new layout | ✅ |
| 2.4 | **Funding.** New currency; hardware and researchers cost Funding; investor income from Intelligence; save migration (v3); balance sim and report updated | ✅ |
| 2.5 | **New screen layout.** Lab tab with only Intelligence and the model; Upgrades tab with Compute / Research / Safety sub-tabs; Benchmarks tab with the resource stats; Training tab placeholder. Green dot on Upgrades (and its sections) when something is affordable | ✅ |
| 2.6 | **Progressive disclosure.** Unlock schedule in Core; locked tabs and systems shown as teasers; one-time intro toasts. Upgrades after 5 taps, Research at Intelligence 8, x10/Max at 10 hardware, Benchmarks in Era 1, Training and Archive in Era 2 (since 2.11 the Archive opens with the first breakthrough), Safety in Era 3 | ✅ |
| 2.7 | **Benchmarks.** Domains, scores from Intelligence × aptitude + RL, benchmark ladders that saturate, radar chart, first effects (Vision/Art and Writing revenue, Coding speed-up). Six domains with 5-rung ladders; capability = (Intelligence above the opening era) × aptitude; toast per saturated benchmark | ✅ |
| 2.8 | **Timed buffs and paper drops** (GDD: arXiv drops). Timed modifiers, floating papers with an 8 s window, weighted buff table, AI Winter. Foundation for combos. Papers every 90–240 s from Era 1, 8 s to tap; six outcomes (Scaling Insight, Viral Demo, Clever Trick, Training Frenzy, Lucky Seed, AI Winter); running buffs shown as chips; dev button "Spawn paper" | ✅ |
| 2.9 | **RL focus and the first minigame** (Writing: pick the better answer), with reward-hacking diminishing returns. From Era 2, 20% of hardware output goes to RL (+2 skill per 10× RL compute, split by focus 0–5 per domain); "Rate the answers": 5 rounds of 6 s, 22 items; each run closes 15% × score × freshness of the gap to a practice limit (2 + half the Intelligence skill); freshness ×0.6 per run, full again after 5 min; save version 4 | ✅ |
| 2.10 | **Story beats and rival events.** Event system with choices; try both rival versions (simple debuff vs. catch-up). 8 story beats (Eras 0–2) wait in an Inbox in the header; each choice gives Funding, Research, Compute, a buff or a cost. Rival events from Era 2 every 20–40 min of play; debuff (−20% Funding, 5 min) or catch-up (−25% until a domain beats the rival's announced score, max 15 min; beating it gives Funding ×2 for 60 s; or pay a counter-launch). Dev menu: switch the rival version, start a rival event. Save version 5 | ✅ |
| 2.11 | **Breakthroughs.** Per-era tech tree bought with Research, "Eureka!" card (REAL/SPECULATIVE), saved to the Archive. 12 breakthroughs (4 per era, Eras 0–2), each needing the one before it in its era; they sit at the top of the Research section. Effects: hardware, researcher and tap multipliers, Intelligence ×1.05–1.1, papers twice as often. Buying one shows a "Eureka!" card; the Archive tab opens with the first and lists discovered cards ("???" for undiscovered ones of eras reached; later eras hidden) | ✅ |
| 2.12 | **Era transitions.** Animated pixel rooms and evolving model for Eras 0–2, using the existing unlock schedule. Device review pending | ✅ |
| 2.13 | **Real-world milestone toasts** and Archive progress for ten lifetime compute comparisons. Offline report includes the highest crossing and separates RL from banked compute | ✅ |
| 2.14 | **Localization foundation.** Unity Localization for device language, stable content keys, English and German preview. Menu, Lab, shop, Archive and offline summaries switch live | ✅ |
| 2.15 | **Final art and audio layer 1** for Eras 0–2 | 🔜 |

### Localization follow-up
Check the first Unity package import and German text fit at 360×640. Translate remaining Training,
benchmark, story, rival and paper text, feedback messages and number formatting before dropping the
Beta label. Keep English as the fallback.

### Training activities for the first three domains
Writing, Coding and Vision & Art each have a five-round activity. The bot now rotates through
them at the same frequency as before. Era 3 stays at 36 h engaged and two days casual.
The extra Coding practice brings Protein Folding forward from day 13.3 to 12.5 engaged.
In this run the engaged bot beat zero rival scores. It trains the contested domain but cycles
minigames in fixed order. Playtest whether targeted practice makes beating a rival feasible.

## Milestone 3 — Alpha: the whole game
| # | Step |
|---|------|
| 3.1 | Eras 3–6 content: hardware, researchers, upgrades, breakthroughs, benchmark ladders; Maths, Science and Agents domains |
| 3.2 | **Minigames for every domain**. Writing, Coding and Art playable. Maths, Science and Agents remain, plus balance against idle RL |
| 3.3 | **Risk and Alignment track.** Hidden until interpretability; green/amber/red |
| 3.4 | **Safety sub-tab.** Projects, evals and the Safety allocation |
| 3.5 | **Incidents.** Timed rolls on amber/red, pay-or-ignore choices, capped at ~2 min of lost income |
| 3.6 | **Self-improvement (RSI).** Coding feeds Research; AI researchers scale with Intelligence |
| 3.7 | **Late-game combos.** Stacking tap buffs, frenzy effects, combo feedback |
| 3.8 | **Auto-buy agent** (Agents domain). Purchase log, Human-in-the-loop toggle, Pause button |
| 3.9 | **Endings and postcards** (Flourishing, Optimizer, Second Place, The Pause) |
| 3.10 | **Prestige.** Legacy, perk tree, Alignment Head Start, challenge runs |
| 3.11 | **Archive tab and glossary** ✅ Initial eleven terms in the vertical slice. Expand as new systems open |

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
| **Two kinds of upgrade.** Hardware upgrades cost **Compute**, unlock at owning 1 / 10 / 25 of a tier and double it (price 10× / 40× / 250× the tier's base cost). Technique upgrades cost **Research** and are the GDD's named techniques | Cookie Clicker-style thresholds give a boost every few minutes. Research-priced techniques give researchers a purpose before breakthroughs exist |
| **Modifiers stack multiplicatively**; tap shares (Data Pipeline) add up | One rule for upgrades, breakthroughs, buffs and perks. `Modifiers` is rebuilt only when the upgrade set changes |
| **Design v2 replaces parts of the GDD** ([DESIGN.md](DESIGN.md)): Funding buys hardware; benchmarks per domain make the model jagged; RL focus plus important minigames with diminishing returns; tapping is meta early and late (combos), minigames in the middle; Risk is a separate track; no rival progress bar, rivals appear as events; everything opens gradually with teasers | The user's redesign: a frontier-lab story with strategy, not a Cookie Clicker reskin. Aimed at semi-active players |
| **Investor income grows exponentially with Intelligence** (`base × 1.4^Intelligence` $/s), and a new lab starts with $15 | Since Intelligence is a log of compute, this is a power of total compute, so money keeps up with the exponential hardware prices. Investors paying for progress also fits the story. Product revenue adds to it with benchmarks |
| **Compute stays a spendable currency** (hardware upgrades cost Compute; hardware itself costs Funding) | Each currency has its own purchases, so buying hardware and buying upgrades don't compete. RL will spend Compute later |
| **No currency counters on the Lab tab.** A green dot on the Upgrades tab (and on each section) says when something is affordable; the Upgrades tab has a small wallet line; full numbers live on the Benchmarks tab | Keeps the main screen to Intelligence and the model (Design v2) while the player still knows when to go shopping |
| **Unlocks are derived, not saved.** Each feature opens on a condition that only grows (taps, Intelligence, era, hardware owned); only the next locked feature is teased as "???" | Old saves open everything they have earned without a migration, and the player always sees exactly one "what's next" |
| **Benchmarks are derived from Intelligence** (plus RL later): capability = (Intelligence − opening era threshold) × aptitude; one ladder level per saturated benchmark | No save change; jaggedness comes from aptitudes until RL lets the player shape it. Products scale with investor income, so revenue keeps up with the exponential economy |
| **The radar chart is a raw mesh**, not the vector API | The vector API is not in the API version the compile check uses; a mesh works everywhere |
| **Buffs and papers are not saved** and do not count during offline time | They last seconds; saving them would add save fields for no gameplay gain. Offline progress clears them |
| **Randomness goes through `IRandomSource`** | Tests and the balance report are repeatable (fixed seed); the game uses a normal random source |
| **RL takes 20% of hardware output once Training opens**, automatically. All of it still counts toward Intelligence; only the bank gets 80%. RL skill = 2 points per 10× RL compute, split by focus weights (0–5, default 1) between open domains | No extra button to forget; log scaling matches the scaling-law theme, and focus makes the jagged frontier a choice |
| **Minigame practice is stored apart from RL and capped** by a limit that rises with Intelligence (2 + half the domain's Intelligence skill). Each run closes a share of the gap; freshness (×0.6 per run, +1 per 5 min, per domain) is the reward-hacking rule | Without a cap, players with many short sessions ran away with a domain. With it, practice keeps a domain ahead of the curve and has to be kept up as Intelligence grows |
| **Story beats wait in an Inbox** (header button, green dot) instead of interrupting; seen and pending ids are saved; beats already due in an older save are marked seen without a message | Semi-active players answer when they like; nothing pops up over a minigame or a purchase |
| **Rival events run on play time only** and pause offline (a catch-up rival can still be beaten offline, RL keeps going). Both versions are in the build; the dev menu switches them | Wall-clock timers made rivals fade while players were away, so they were never felt. The version decision needs playtests, which a switch makes cheap |
| **Catch-up rivals can be answered with a counter-launch** (Funding) | In stretches where skill barely moves, the skill path alone would mean a penalty the player can do nothing about |
| **The tap sound is quiet and throttled** (one per 60 ms at most) | Playtest feedback: the first tap sound got annoying at speed |
| **Breakthroughs are upgrades with a card**: Research cost, an era gate and `Requires` (the previous breakthrough of the era). Owned ones are saved as upgrade ids, so no new save fields | Reuses the shop, modifiers and saves; the chain gives each era a visible tech-tree order |
| **Breakthroughs can multiply Intelligence** (×1.05–1.1) and paper frequency | Gives Research a goal beyond more output and makes the era gates move; the multiplier applies to the whole log curve, so it is shown and saved consistently |
| **The Archive opens with the first breakthrough**, not in Era 2 | The Eureka card has to land somewhere the player can read again; the tab now has content from minute one |
| **Universal Approximation (1989) and LSTM (1997)** fill Era 0 instead of "Backpropagation" alone; **AlphaGo is "Superhuman Go"** | Four real milestones per era with years; no product names |

## Naming rule: replacements for brand names in the GDD
Planned content that uses a company's product or trademark gets a generic name. Proposals, to confirm when each item is built:

| GDD name | Owner | Use instead | Built |
|---|---|---|---|
| Codex (tab) | OpenAI product | **Archive** | ✅ |
| TPU Pod | Google | **Tensor Pod** (id stays `hw.tpu_pod`) | ✅ |
| NVLink (flavour text) | NVIDIA | "fast interconnects" | ✅ |
| CUDA (upgrade) | NVIDIA | **GPU Programming** | ✅ |
| Tensor Cores (upgrade) | NVIDIA | **Matrix Units** | ✅ |
| arXiv drops | Cornell University | **Paper drops** ("preprint") | ⬜ |
| AlphaGo (breakthrough) | Google DeepMind | **Superhuman Go** | ✅ |
| AlphaFold (breakthrough) | Google DeepMind | **Protein Folding** | ⬜ |
| Constitutional AI (breakthrough) | Anthropic term | **Principle-Based Training** | ⬜ |
| GPT-3 (milestone toast) | OpenAI | "a famous 2020 language model's training run" | ⬜ |

## Open questions
From the GDD (still open) plus ones found while building:
- [x] **Researcher costs**: paid in **Funding** (Design v2). Prices still placeholders
- [ ] Design v2 open questions: see [DESIGN.md](DESIGN.md#12-open-questions)
- [ ] **Intelligence scale k** is 3.5 for now (Era 1 ≈ 700 FLOP, Era 2 ≈ 14 MFLOP). Re-tune with breakthroughs
- [ ] **Perceptron breakthrough "unlocks taps ×2"**: tapping currently works from the start. Is that the intent?
- [ ] Should the Alignment Gap stay hidden until Interpretability?
- [ ] How punishing should incidents be?
- [ ] Is auto-buy fun or frustrating? (playtest)
- [ ] Who reviews the breakthrough and incident texts?
- [ ] Can the Archive mention real models and labs in historical text (e.g. "a 2020 language model" vs. naming it)? Legal check
- [ ] Steam/web port: does the portrait layout adapt?
