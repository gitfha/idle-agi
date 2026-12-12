# Architecture

## Layers

```
Assets/IdleAGI/
├── Scripts/
│   ├── Core/      IdleAGI.Core     Pure C#. NO UnityEngine. All game rules and data.
│   │   ├── Content/      Static definitions (generators, eras, upgrades, features, domains) + BalanceConfig + catalogs
│   │   ├── Economy/      Currencies, cost curve
│   │   ├── Minigames/    TrainingActivity catalog, timed two-choice PreferenceGame, pixel transforms and prompts
│   │   ├── Numbers/      Number formatting
│   │   ├── Persistence/  SaveData DTO, mapper (validation + migrations), ISaveStore
│   │   ├── Presentation/ Testable display rules (rows, sections, teasers, domains, training texts,
│   │   │                 breakthrough tags and Archive entries)
│   │   ├── Simulation/   GameSimulation (the rules, incl. RL and minigame rewards; story beats and rivals in
│   │   │                 GameSimulation.Story.cs), Modifiers (all multipliers combined),
│   │   │                 buffs and papers, offline progress, tap limiter
│   │   └── State/        GameState: mutable run data, no logic
│   └── Runtime/   IdleAGI.Runtime  Unity glue: bootstrap, frame loop, file saves
│       ├── Feedback/     SfxPlayer + SfxSynth (generated placeholder sounds), Haptics
│       └── UI/           GameUI (panel host), MainScreenPresenter, one small View per tab or zone,
│                         ModelView (12 fps LabScene texture driven by LabState and owned equipment),
│                         LabScene.Rooms (cached backdrop), LabScene.Workstation (live foreground),
│                         LabDigits (pixel readout updated when the formatted value changes),
│                         PixelArt (shared drawing code for the Lab and PixelIcon),
│                         FxLayer (pooled floating numbers + particles), tooltip, toast
├── UI/Resources/IdleAGI/ MainScreen.uxml (layout), MainScreen.uss (styles), RuntimeTheme.tss
└── Tests/
    └── EditMode/  IdleAGI.Core.Tests  NUnit tests for Core (run in Unity AND in .NET)
Tools/CoreTests/           .NET project that runs the Core tests for CI and Unity-less sessions
Tools/RuntimeCompileCheck/ Compiles all scripts against UnityEngine reference DLLs (smoke check)
Tools/BalanceSim/          Bot plays the real Core rules for 3 player profiles → docs/balance/REPORT.md
```

**Dependency rule:** `Runtime → Core`, never the other way. `IdleAGI.Core.asmdef` sets
`noEngineReferences: true`, so Unity refuses to compile Core code that touches UnityEngine.

## Principles
1. **Rules live in Core; Unity only presents.** MonoBehaviours read from `GameSimulation` and call its
   methods (`TryTap`, `TryBuy`, …). They never change `GameState` directly.
2. **No hidden clocks.** Core never reads the time; callers pass `deltaSeconds` or the time away.
   That keeps it deterministic, testable and fast-forwardable (offline progress, balance simulator).
3. **Definitions are immutable, state is plain data.** `GeneratorDefinition` (what a thing *is*)
   is separate from `GameState` (how many you *own*). Saves only store state, keyed by stable ids.
4. **Stable ids are forever.** `hw.gaming_gpu` is used in saves and is used for localization
   keys. Renaming a display name is fine; changing an id needs a save migration.
5. **Tunable numbers live in `BalanceConfig` or content catalogs,** never inline in logic.
6. **Every Core change comes with tests.** CI runs them on every push.

## UI (Model-View-Presenter)
- **Views** (`TopBarView`, `ShopSheetView`, …) find their elements by name, render what they are
  given, and raise C# events for player intent (`BuyRequested`, `Tapped`). They never touch the simulation.
- **`MainScreenPresenter`** handles those events by calling `GameSimulation`, then redraws.
- **`GameUI`** creates the panel, applies whole-number scaling (360×640 × 1, 2, 3…), and refreshes
  10×/s. Player actions refresh immediately.
- Text and state rules that can be tested (what a row says, when it is locked) live in `Core/Presentation`.
- **Feedback follows simulation events**, not button clicks: `GameSimulation.Purchased` and
  `EraReached` trigger effects, sound and haptics, so purchases made by the model itself (auto-buy,
  Milestone 4) get the same feedback. Tap feedback is the exception: it needs the finger position.
- Effects are pooled. Nothing is allocated per tap.

## Running the tests
- **In Unity:** Window → General → Test Runner → EditMode → Run All.
- **Without Unity:**
  ```bash
  dotnet test Tools/CoreTests/IdleAGI.Core.Tests.csproj
  ```

## Runtime flow
1. `GameBootstrap` and `GameUI` spawn themselves on Play, in any scene.
2. It loads `save.json` (or the `.bak`), rebuilds `GameState`, and applies offline progress.
3. Each frame: `Simulation.Tick(dt)`, with dt clamped to 1 s. It autosaves every 30 s and on
   pause and quit. On resume, the time away is credited through the offline rules.

## Compute comparisons

The Archive derives milestones from lifetime FLOP, so old saves need no migration. The presenter
starts at the loaded total. Offline reports capture the totals before and after the grant, including
RL. The popup summarizes multiple crossings and the Archive retains every reached comparison.

Image and layer estimates count two operations per multiply-add. The supercomputer comparisons
use the first public TOP500 LINPACK results beyond each threshold in June 1997, June 2008 and
June 2022 (https://www.top500.org/lists/top500/). The 2020 training estimate comes from
Brown et al., Appendix D, https://arxiv.org/abs/2005.14165.

## Language selection

The menu stores en, de or auto in the device preference ui.language. English is the default.
Auto uses Unity's built-in Application.systemLanguage. German devices select German,
and all other devices use English. The game needs no external localization package.

GameText resolves display strings independently of simulation data. The German preview uses a
synchronous C# dictionary keyed by content ID with .text or .flavor suffixes for descriptions.
English strings come from the original catalog. InterfaceLabels updates static controls, while
views receive the selected GameText for changing content. Keep locked names masked on switches.
LocalizationTests checks catalog coverage and save round-tripping.
