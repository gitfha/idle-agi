# Architecture

## Layers

```
Assets/IdleAGI/
├── Scripts/
│   ├── Core/      IdleAGI.Core     Pure C#. NO UnityEngine. All game rules and data.
│   │   ├── Content/      Static definitions (generators, eras) + BalanceConfig + catalogs
│   │   ├── Economy/      Currencies, cost curve
│   │   ├── Numbers/      Number formatting
│   │   ├── Persistence/  SaveData DTO, mapper (validation + migrations), ISaveStore
│   │   ├── Simulation/   GameSimulation (the rules), offline progress, tap limiter
│   │   └── State/        GameState: mutable run data, no logic
│   └── Runtime/   IdleAGI.Runtime  Unity glue: bootstrap, frame loop, file saves, UI
└── Tests/
    └── EditMode/  IdleAGI.Core.Tests  NUnit tests for Core (run in Unity AND in .NET)
Tools/CoreTests/   .NET project that compiles Core + tests for CI and Unity-less sessions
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
4. **Stable ids are forever.** `hw.gaming_gpu` is used in saves and will be used for localization
   keys. Renaming a display name is fine; changing an id needs a save migration.
5. **Tunable numbers live in `BalanceConfig` or content catalogs,** never inline in logic.
6. **Every Core change comes with tests.** CI runs them on every push.

## Running the tests
- **In Unity:** Window → General → Test Runner → EditMode → Run All.
- **Without Unity:**
  ```bash
  dotnet test Tools/CoreTests/IdleAGI.Core.Tests.csproj
  ```

## Runtime flow
1. `Assets/IdleAGI/Main.unity` contains the camera, `GameBootstrap` and `GarageHud`. An empty editor scene also auto-spawns the bootstrap and HUD on Play.
2. It loads `save.json` (or the `.bak`), rebuilds `GameState`, and applies offline progress.
3. Each frame: `Simulation.Tick(dt)`, with dt clamped to 1 s. It autosaves every 30 s and on
   pause and quit. On resume, the time away is credited through the offline rules.

4. `GarageHud` maps safe-area input to the 360×640 screen. `GarageScreen` handles actions and draws the interface using `PixelCanvas` and `GarageArt`. The point-filtered texture overlays the garage background. Only the presenter uses Unity APIs. The .NET test project also compiles these three portable presentation files and exercises them in `Tools/CoreTests/GarageScreenTests.cs`.
5. `Tools/Balance` runs the same Core in one-second increments. It buys a calculator and a student, then picks the unlocked hardware with the shortest payback. It stops tapping after Perceptron. This is a continuous-session benchmark, not an offline player model.
