# Idle AGI — Design v2

This document is the current design. Where it differs from the original
[Game Design Document](GameDesignDocument.pdf) (GDD), **this document wins**. Everything the GDD has
that is not changed here (eras, hardware tiers, techniques, Alignment, endings, prestige,
the Archive) still applies.

Status: agreed direction, numbers provisional. Open points are marked **(to test)**.

---

## 1. Pitch and pillars

You run a frontier AI lab racing towards superintelligence. You buy compute, hire researchers,
train a model, shape what it is good at, and decide how much safety you can afford.

1. **Intelligence is the goal; compute is the means.** Intelligence stays the headline number.
2. **The model is jagged.** It can be superhuman at maths and mediocre at writing. What it is good at
   changes what your lab can do. That is the strategy layer.
3. **A lab, not a cookie.** Money, products, rivals, the board and safety make it feel like the real race.
4. **Complexity arrives gradually.** The first minute is "tap the model". Every new system is teased
   before it opens and introduced on its own.
5. **Real AI history, no brands.** Techniques and paper names are fine; company and product names are not
   (see the roadmap's naming table).

## 2. Who it is for

**Semi-active players**: a few sessions a day, happy to play a short minigame or chase a combo, not willing
to grind. Fully idle players can still progress (more slowly); hyper-active players hit diminishing
returns instead of breaking the economy.

## 3. Resources

| Resource | What it is | Comes from | Spent on |
|---|---|---|---|
| **Funding** ($) | Money | Investors (scales with Intelligence), later product revenue (scales with Writing, Art, Coding…) and funding rounds at milestones | Hardware, researchers, some upgrades |
| **Compute** (FLOP) | Training progress | Hardware, taps | Accumulates into Intelligence; RL capacity; compute-priced upgrades |
| **Research** (RP) | Ideas | Researchers, later the model itself (Coding) | Technique upgrades, breakthroughs |
| **Intelligence** | General capability | Derived: `k · log10(total compute)` × breakthroughs | Nothing: sets the era, raises every benchmark, attracts funding |
| **Benchmarks** | Skill per domain (section 4) | Intelligence + RL in that domain | Nothing: unlock effects |
| **Risk / Alignment** | Separate safety track (section 7) | Capabilities raise risk; safety work lowers it | Nothing: drives incidents and endings |

**The main loop:** Funding buys hardware → hardware produces Compute → total Compute raises Intelligence →
Intelligence attracts more Funding and raises benchmarks → benchmarks unlock products (more Funding) and
internal speed-ups (more Research, cheaper upgrades).

Change from the prototype: hardware and researchers cost **Funding**, not Compute ("compute buying compute"
made no sense). Needs a save migration.

## 4. Benchmarks and the jagged frontier

### Domains
Each domain has a **score**: roughly general Intelligence × the domain's natural aptitude, plus the RL
invested in it. Scores are shown on a **radar chart** on the Benchmarks screen, the game's signature visual:
you watch the model's profile go spiky.

| Domain | Opens in | What a high score does |
|---|---|---|
| **Vision / Art** | Era 1 (image recognition was deep learning's first big win) | Image product → revenue |
| **Writing** | Era 2 (transformers) | Chat product → revenue, the biggest early earner |
| **Coding** | Era 2 | **Internal use:** the model speeds up your lab (Research ×, cheaper upgrades). At the top end it leads into self-improvement (Era 4) |
| **Maths** | Era 3 | Cheaper, faster breakthroughs |
| **Science** | Era 3 | Breakthroughs, Archive entries, prestige bonuses |
| **Agents** | Era 4 | Automation: auto-buy, offline efficiency. Raises risk the most |

Candidates to add later **(to test)**: Reasoning/puzzles, Speech/Audio, Robotics, Medicine, Games.
Persuasion, cyber and similar are **not** domains: they belong to the Risk track.

### Benchmark ladders
Each domain has a ladder of named benchmarks (generic names, e.g. "grade-school maths", "olympiad maths",
"open research problems"). A benchmark shows a percentage; when it **saturates**, the next, harder one
appears. That mirrors how real benchmarks get used up, and gives a steady stream of small milestones.

### RL (post-training)
- **RL capacity** is a share of your Compute (20% of hardware output, automatically, from Era 2). You split
  it between domains with an **RL focus** setting (0–5 per domain). This is the idle part: it runs on its own.
  Every 10× more RL compute adds the same skill (+2), like the scaling law for Intelligence.
- You cannot max everything. "All-in on Coding for a faster takeoff" vs. "Writing and Art for revenue"
  is a real choice.
- Re-focusing is allowed at any time; scores already gained stay (perhaps with slow decay: **to test**).

## 5. Minigames ("RL environments")

Minigames are **important**: in the mid game they are the strongest way to raise a domain. Each is
20–40 seconds, one per domain, playable with one thumb.

| Domain | Minigame idea | Real concept it teaches |
|---|---|---|
| Writing | Pick the better of two answers | Preference learning (RLHF) |
| Coding | Pick the line that passes both tests | Code RL with unit tests |
| Maths | Quick pattern or arithmetic puzzle | Verifiable rewards |
| Vision / Art | Match a mirrored or rotated pixel sprite | Labelled data, contrastive learning |
| Science | Pick the experiment that tests a hypothesis | Hypothesis search |
| Agents | Plan a short route through steps | Multi-step tool use |

**Diminishing returns** keep them from becoming a grind: each play in a short window earns less, recovering
over time. In-world this is **reward hacking**: train on the same environment too often and the model
learns to game it ("Your model found a shortcut. Reward ×0.6"). Fresh environments (other domains,
waiting, upgrades) restore full value.

**Practice limit** (step 2.9): minigame skill ("practice") is capped at 2 + half of the skill Intelligence gives the
domain. Each run closes part of the gap to the limit, so practice keeps a domain ahead of the curve but cannot run
away, and players who never play are not left hopelessly behind.

## 6. The tapping arc

| Phase | What is meta | Why |
|---|---|---|
| **Early** (Era 0–1) | **Tapping**: each tap is a training step | Simple, instant, teaches the loop |
| **Mid** (Era 2–3) | **Minigames and RL focus** | Strategy and variety; taps fade (Data Pipeline keeps them useful) |
| **Late** (Era 4+) | **Combo hunting**: stack several multiplicative buffs, then tap as fast as possible | The Cookie Clicker high point, with a lab theme |

**Buffs** that can stack (all timed modifiers on top of the existing `Modifiers` system):
- **Paper drops** (GDD: arXiv drops): tap a floating paper within ~8 s for a random buff.
- **Minigame streaks**: a perfect run grants a short "on a roll" buff.
- **Story choices**: e.g. "crunch week": ×3 taps for 30 s, then a Funding cost.
- **Late-game tap buffs**: e.g. "Training frenzy": taps ×N while active.

## 7. Safety and risk (separate from benchmarks)

- A separate **Risk** track, compared with **Alignment** (the GDD's Alignment Gap). It is not a domain
  and does not appear on the radar.
- Risk rises with capabilities, mostly Agents, high Coding and Science, and with speed (how fast
  Intelligence grows).
- Alignment rises with safety research, evals and interpretability (Safety sub-tab, Safety allocation).
- Hidden or fuzzy at first; revealed by the first interpretability upgrade (GDD idea kept).
- Consequences: incidents (GDD), story beats, and which ending you get.

## 8. Competition and story beats

- **No rival progress bar.** Competition arrives as **events**: "A rival lab just released a new frontier model."
- Two versions **(to test)**:
  - **Simple:** a short debuff (e.g. revenue −20% for 5 min).
  - **Catch-up:** your revenue drops until one of your benchmarks beats the rival's announced score.
  - Both are built (step 2.10) and switchable in the dev menu. Rivals come every 20–40 min of play from Era 2 and
    pause while you are away. Catch-up: the rival's score is your skill + max(0.5, 5%); beating it gives
    Funding ×2 for 60 s; a **counter-launch** (2 min of Funding income) ends it at once; at most 15 min of play.
    With RL running, directing at least 60% of training to the challenged domain runs the penalty
    timer at 4× speed (3 min 45 s for a full event). Only beating the score grants the Funding bonus.
- **Story beats**: short messages from the board, investors, regulators and your safety team, many with a
  choice. They wait in an **Inbox** in the top left corner until answered. Examples: "Your model passed the bar exam. The board wants a product launch." "Safety team
  requests two weeks for evals." Choices give buffs, debuffs, Funding or Risk changes.

## 9. Progressive disclosure

Nothing appears before it matters. Locked tabs and systems are shown as **teasers** ("???",
a silhouette, a one-line hint) shortly before they open.

| When (approx.) | What opens |
|---|---|
| Start | The model to tap, Intelligence |
| 5 taps | Upgrades tab: Funding and hardware |
| Intelligence 8 (~1–3 min) | Researchers and Research |
| 10 hardware owned | Bulk buying (x10, Max) |
| First breakthrough (~1 min) | Archive tab: Eureka cards, "???" for those still to find |
| Era 1 | Benchmarks tab (Vision/Art only), first paper drops |
| Era 2 | Training tab; Writing and Coding, RL focus, first minigames, product revenue, first rival event |
| Era 2–3 | Safety sub-tab, Risk revealed later by interpretability |
| Era 3 | Maths and Science, story beats with bigger choices |
| Era 4 | Agents, self-improvement, combo-focused buffs |

## 10. Screen layout

| Tab | Contents |
|---|---|
| **Lab** (main) | Intelligence at the top and the model to tap. Nothing else; buffs and drops appear over it |
| **Upgrades** | Sub-tabs: **Compute** (hardware), **Research** (researchers, techniques), **Safety** (later) |
| **Benchmarks** | Funding, Compute, Research and their rates; the domain radar; benchmark ladders |
| **Training** | RL focus and the minigames (opens in Era 2) |
| **Archive** | Breakthroughs and glossary (unchanged) |

## 11. What this changes in the existing build

- **Kept:** the pure Core, saves with migrations, number formatting, the `Modifiers`/upgrade system
  (benchmark effects and buffs build on it), the balance simulator, feedback (sound, haptics, effects).
- **Changed:** hardware and researchers cost Funding (save migration); the main screen loses the shop
  sheet; tabs are reorganised; the rival lab bar is dropped.
- **New:** Funding, benchmarks and domains, RL focus, minigames, timed buffs, story events, teasers.

## 12. Open questions

- [ ] Exact formula for domain scores (aptitude × Intelligence + RL) and how quickly RL saturates
- [ ] Should benchmark scores decay without RL? (to test)
- [ ] Rival events: simple debuff or catch-up mechanic? (to test: both built, switch in the dev menu)
- [ ] How strong may minigames be relative to idle RL before idle players feel left behind? (First answer: the
  practice limit; by day 30 an engaged player's Writing gives +175% Funding vs. +142% without minigames. Playtest.)
- [ ] Which extra domains, if any? (Reasoning, Speech, Robotics, Medicine, Games)
- [x] Early Funding: $15 seed money, then investor income from Intelligence (`$1/s × 1.4^Intelligence`). Funding rounds at milestones may come later
