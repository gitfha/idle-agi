# Notes for Claude

Idle AGI: a portrait pixel-art idle clicker for mobile, built in **Unity 6000.6.11f1**.
- Design: `docs/DESIGN.md` (current, wins over the GDD) and `docs/GameDesignDocument.pdf` (original GDD)
- Plan: `docs/ROADMAP.md` (update step status when finishing one)
- Where the roadmap's decisions log differs from the GDD, the log wins (e.g. GDD "Capability" = Intelligence).
- Code structure and rules: `docs/ARCHITECTURE.md`. Read it before changing code.

## Hard rules
- Game rules go in `Assets/IdleAGI/Scripts/Core` (namespace `IdleAGI.Core.*`). It must never
  reference UnityEngine. Unity-specific code goes in `Scripts/Runtime`.
- C# 9 max (Unity's compiler): no file-scoped namespaces, no global usings, no `record`/`init`.
- Every Core change needs NUnit tests in `Assets/IdleAGI/Tests/EditMode`. Before committing, run:
  `dotnet test Tools/CoreTests/IdleAGI.Core.Tests.csproj` (warnings are errors).
  If `dotnet` is missing in a cloud session: `apt-get install -y dotnet-sdk-8.0`.
  Unity's NUnit is older than the .NET one: in tests use `Has.Member` (collections) and
  `Contains.Substring` (strings), never `Does.Contain` (CI rejects it).
- After changing Runtime code, also run both builds of `Tools/RuntimeCompileCheck` (see its csproj).
  It is approximate (Unity 2021.3 desktop API, members may appear public that are protected in Unity,
  mobile-only APIs need stubs in its `Stubs/`); the user's Unity is the final check.
- After changing balance numbers or content, regenerate `docs/balance/REPORT.md` with `Tools/BalanceSim`
  (see its README) and compare it with the previous version.
- UI: UI Toolkit. Layout in `Assets/IdleAGI/UI/Resources/IdleAGI/*.uxml|uss`, views in
  `Scripts/Runtime/UI`. Display rules that can be tested (labels, states) go in `Core/Presentation`.
- Git LFS cannot be pushed from cloud sessions: don't commit or re-stage binary assets here.
- Work directly on `main` (the user approved this); the user pulls with GitHub Desktop.
- No brand or product names in game text (companies' products, trademarks, real labs). Use the
  replacements in the roadmap's naming table; add new ones there. Technique and paper names are OK.
- Content ids (e.g. `hw.gaming_gpu`) are stored in saves: never rename them without a save migration
  (`SaveData.CurrentVersion` + `SaveMapper`).
- Never edit or commit `Library/`, `Temp/`, `Logs/`, `UserSettings/`.
- Every asset in `Assets/` needs its `.meta` committed. Files created outside Unity get their
  `.meta` generated when the user next opens Unity, and the user commits them.
- Binary assets (images, audio, models) go through Git LFS (see `.gitattributes`).
