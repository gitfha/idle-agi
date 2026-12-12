# Idle AGI — Roadmap

A little model wakes up in a garage. Over a few weeks, the player grows attached to it,
shapes its strengths and decides how much autonomy to give it. The final scene should
show what those choices meant for the model, the lab and the world outside.

**Next up — 2.5b, character and feedback.** Build on the new rooms with working, resting and
discovery reactions. Check 2.5a on Android in parallel. From a new save, compare the notebook,
calculator, first desktop, first hire and framed Perceptron. Check the Intelligence digits and
long press, the model tap area and era changes on a portrait screen.

[Design v2](DESIGN.md) defines the game and takes precedence over the
[original design document](GameDesignDocument.pdf) where they differ.
See [architecture](ARCHITECTURE.md) for implementation and the [balance report](balance/REPORT.md)
for simulation results. The [original roadmap](ROADMAP-original.md) preserves the old step numbers,
decisions and balance experiments through commit `244a9f1`.

## Where the game stands

| Area | Playable today | Remaining work |
|---|---|---|
| Milestone 1 · Prototype | Tapping, purchases, offline income, versioned saves with backup, automated tests and simulator | First recorded Android phone playtest (old 1.6) |
| Milestone 2 · Eras 0–2 | Animated Lab, five tabs, Funding, Compute, Research, 38 upgrades including 12 breakthroughs, paper drops, stories and rivals | Art, audio, onboarding and playtesting in 2.5 |
| Training | Radar, benchmark ladders, RL focus and three activities for Writing, Coding and Vision & Art | Distinct rewards and activities for Maths, Science and Agents |
| Archive and languages | Discovery cards, ten compute milestones, eleven glossary entries, English and German preview | Complete German coverage, verify phone layout and expand the Archive alongside new systems |
| Era 3 onward | Era thresholds exist. Maths and Science open in Era 3 with Research bonuses. Safety opens onto a placeholder | New rooms, purchases, safety decisions, automation, endings and replay |

The milestones below follow the order a player should experience the game. Check a box
when the feature is implemented and tested. Record outstanding device checks separately.
Letters distinguish the new **Milestone 2.5** from the original **step 2.5** (the five-tab layout).

## Milestone 2.5 — Make the first three eras feel alive

**Goal** — A new player understands the first purchase, sees the lab grow and has a reason to return tomorrow.

- [x] **2.5a · Lab art.** Establish the palette, pixel typography, icons and visual hierarchy in the garage.
  The garage, sunset office and server hall share pixel digits, era badges and a fixed tap position.
  The era badge lives in Menu. The Lab keeps the model clear of persistent tap labels.
  Purchases change the workstation based on owned items. Scene renders and automated checks
  complete. Unity layout and Android playtest pending under 2.5g.
- [ ] **2.5b · Character and feedback.** Animate researchers working and taking breaks, equipment
  arriving and the model reacting to taps, waiting and discoveries. Give breakthroughs and era changes
  distinct celebrations. Add time-of-day lighting and occasional weather where they help the scene.
- [ ] **2.5c · Sound and accessibility.** Introduce an original chiptune theme that gains a layer per era.
  Give taps, purchases, papers and breakthroughs distinct sounds. Add independent music and effects
  controls, reduced motion and flash settings, and icons alongside color cues.
- [ ] **2.5d · First session and return.** Walk through the first five taps, calculator, researcher and
  breakthrough one prompt at a time. Show the next useful action on return alongside the existing
  offline earnings, RL contribution and milestone summary. Keep currency counters off the Lab.
- [ ] **2.5e · Visual research tree.** Map the twelve existing discoveries and prerequisites in Research.
  Show cost, effect and the next available branch without revealing future cards. Keep purchases
  accessible in a list. Add illustrations, optional deeper explanations and sources to the Archive.
- [ ] **2.5f · Rivals.** Give recurring fictional labs distinct specialties, voices and offers. Compare
  the two event modes and test targeted practice, focused defense and an immediate paid response.
  A player should understand what a win earns and how it differs from waiting out the penalty.
- [ ] **2.5g · German and phone testing.** Finish Training, benchmarks, stories, rivals, papers,
  feedback and number formatting. Test both languages at 360×640 and on Android early in 2.5a,
  then repeat after the UI changes. Check safe areas, touch targets, audio, heat, suspend and resume.
- [ ] **2.5h · Plan the endings.** Sketch how oversight, competition and cooperation affect each
  outcome. Define what resets and what survives a new lab before adding permanent choices.
  Resolve how Second Place can happen through events without a permanent race meter.

**Playtest before moving on** — Start fresh without developer grants. Can a player explain what
the first researcher does, spot the next discovery and tell the three rooms apart without labels?
Reopen an older save, collect offline income once and verify that unlocked cards remain available.

## Milestone 3 — Assistant Era

**Goal** — Two labs with the same Intelligence can look, earn and behave differently.

- [ ] **3.1 · Bridge into Era 3.** Add a city-view headquarters, an evolved assistant, new hardware,
  staff, techniques and discoveries. Give returning Era 3 saves immediate access to the new content.
  Check that players can afford the next tier with the tools available before it unlocks.
- [ ] **3.2 · Specialization.** Prototype a choice between commercial and scientific research.
  Show the trade-off before committing and allow a change of direction. Test efficiency, autonomy
  and responsible development as additional paths. Reflect the choice in the room and story.
- [ ] **3.3 · Products and skills.** Let players decide what to launch using their strongest skills.
  Give Maths a puzzle activity and cheaper breakthroughs. Give Science a hypothesis-testing activity,
  discoveries and Archive entries. Compare each path with idle training.
- [ ] **3.4 · Safety and Alignment.** Introduce early clues in Eras 0–1 through mistakes and research
  dilemmas. Offer interpretability in Era 2. Reveal Risk and Alignment by Era 3 with text, icons and
  explanations. Replace the empty Safety section with evaluations, projects and a training allocation.
- [ ] **3.5 · Consequences.** Let safety work improve reliability or investor trust. Start with
  recoverable incidents and clear choices, with losses capped near two minutes of income.
  Add recurring staff and rival decisions that can matter at the ending.

**Playtest before moving on** — Compare a revenue-focused lab with a research-focused lab.
Both should reach Era 4. A player should be able to explain a warning, act on it and see the result.

## Milestone 4 — Agent Era

**Goal** — The player decides what the model can do on their behalf.

- [ ] **4.1** Build an automated facility, robotic staff, new compute tiers and a model that visibly
  takes initiative. Add a short planning minigame and meaningful rewards to the Agents ladder.
- [ ] **4.2** Introduce AI researchers and recursive self-improvement. Simulate the feedback between
  Coding, Research, Intelligence and income before tuning the next era.
- [ ] **4.3** Add auto-buy with priorities, spending limits, approval mode, a purchase log and Pause.
  Extend it to offline sessions only after the player can predict and override its decisions.
- [ ] **4.4** Add oversight projects, incidents involving delegated tasks and opportunities to
  compete or cooperate with recurring labs. Show the risks of expanding permissions.

**Playtest before moving on** — Run the same save manually and with automation. Verify spending
limits, pause behavior, an understandable return report and progress without automation.

## Milestone 5 — Takeoff, Superintelligence and the first ending

**Goal** — Finish a complete run and understand which decisions led to the outcome.

- [ ] **5.1** Expand into planet-scale and orbital infrastructure. Accelerate music and production,
  add optional tap combos and test long offline jumps, numerical limits and skipped thresholds.
- [ ] **5.2** Make the final environment respond to the lab's choices. Connect oversight, rival events
  and the possibility of a coordination treaty. Define outcome precedence for overlapping conditions.
- [ ] **5.3** Deliver four animated postcards. **Flourishing** rewards effective oversight,
  **Optimizer** follows uncontrolled growth, **Second Place** reflects a competitor's lead and
  **The Pause** follows cooperation. Explain the outcome and save the postcard.
- [ ] **5.4** Implement the first New Lab reset. Preview Legacy rewards and exactly what carries
  over, including collected endings. Protect the previous save and test interrupted resets.

**Playtest before moving on** — Reproduce every ending from a test save. Complete a casual run,
start a second lab and verify that the player can pursue a different outcome.

## Milestone 6 — Reasons to play again

- [ ] Expand Legacy into a perk tree with different starting strategies, including an Alignment head start.
- [ ] Introduce challenge runs, secret discoveries and optional hidden endings after the main four work.
- [ ] Start with 20–30 achievements tied to interesting decisions. Add cosmetic Lab customization.
- [ ] Expand the educational Archive with incident and ending entries, references and glossary terms.
- [ ] Compare second runs with first runs. Look for new decisions and routes as well as faster progress.

## Milestone 7 — Beta and release

- [ ] **Balance and quality.** Compare simulations with human playtests and privacy-respecting analytics.
  Review accessibility, translations, historical claims, sources, names and store requirements.
- [ ] **Mobile reliability.** Test Android and iOS, including haptics, small displays, low-power mode,
  frame pacing and install size (target below 150 MB). Test upgrades from earlier save versions.
- [ ] **Player data.** Add platform cloud saves with conflict recovery. Keep notifications optional
  and limited to one per day. Test offline play and recovery after a failed sync.
- [ ] **Business model.** Evaluate a supporter pack, cosmetics and capped optional rewarded ads.
  Never sell Alignment. Verify that a free player can reach every core ending.
- [ ] **Release.** Prepare store pages, soft-launch in one or two markets, review retention and
  crash reports, fix critical issues, then release globally on iOS and Android.

**Deferred** — Revisit daily and weekly events, a larger achievement list, additional domains,
more languages and desktop or web ports after the mobile game has repeat players. Keep earned
benchmark progress through absences. Practice freshness can recover while players are away.

## Progression targets

These are proposed elapsed times from installation for a casual player. The measured columns
come from the [current bot profiles](../Tools/BalanceSim/README.md) at the time of this rewrite.
They describe the existing content and are not forecasts of human play.

| Era | Intelligence | Casual target | Casual simulation | Engaged simulation |
|---|---:|---|---|---|
| 0 · Perceptron Garage | 0 | Start | Start | Start |
| 1 · Deep Learning Spark | 10 | 1–3 minutes | 1.5 minutes | 1 minute |
| 2 · Transformer Era | 25 | First day | 6 hours | 1.5 hours |
| 3 · Assistant Era | 45 | Day 2–3 | 2 days | 36 hours |
| 4 · Agent Era | 70 | Day 5–7 | Beyond 30-day test | Beyond 30-day test |
| 5 · Takeoff | 100 | Day 12–16 | Unreached | Unreached |
| 6 · Superintelligence | 150 | Day 21–28 | Unreached | Unreached |

**What to investigate first**

1. The casual bot buys the Perceptron after about 72 seconds and the active bot after 51 seconds.
   Check the first minute on a phone before changing the introductory cost again.
2. Both longer simulations finish day 30 near Intelligence 60 with all 38 upgrades. Add the Era 3
   economy before changing the global Intelligence formula. Check whether Protein Folding, an Era 2
   card reached around day 12–14, should remain a long-term discovery or move earlier.
3. No bot beat a rival score in the current report. Focused defense can clear a 15-minute penalty
   in 3 minutes 45 seconds. The bot waits five minutes before paying and rotates activities on a
   fixed schedule. Test other strategies before drawing conclusions about difficulty.

## Decisions log

- Keep the five tabs and a clear central model. Each new system gets a teaser and a useful first action.
- Funding buys hardware and staff. Compute buys hardware upgrades. Research buys techniques and
  breakthroughs. Lifetime compute includes RL and spending never reduces Intelligence.
- At present, RL uses 20% of hardware output when Training opens. Practice has a per-domain cap
  and diminishing returns. Compare active, engaged and casual profiles after each economy change.
- Keep Risk separate from the six benchmark domains. Competition arrives through events.
  Avoid permanent penalties for taking a break.
- Keep Unity UI Toolkit, pure C# simulation rules, deterministic tests and versioned saves.
  Preserve content IDs and migrate existing saves. Store device preferences separately.
- Run Core tests and the relevant runtime compile checks for code changes. Regenerate the
  [balance report](balance/REPORT.md) after content or economy changes. Verify new packages
  and player-facing changes in Unity. Record phone results separately from automated checks.

## Naming rule: replacements for brand names in the GDD

Use generic names for real companies, labs and products in game text. Technique and paper names
can remain subject to review. Keep historical sources available for fact-checking.

| Original reference | In-game wording |
|---|---|
| Codex | Archive |
| TPU Pod | Tensor Pod (save ID `hw.tpu_pod`) |
| NVLink | Fast interconnects |
| CUDA | GPU Programming |
| Tensor Cores | Matrix Units |
| arXiv drops | Paper drops |
| AlphaGo | Superhuman Go |
| AlphaFold | Protein Folding |
| Constitutional AI | Principle-Based Training (planned) |
| GPT-3 training run | A 175-billion-parameter language model trained in 2020 |
