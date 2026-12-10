# Notes for Claude

Idle AGI: a portrait pixel-art idle clicker for mobile, built in **Unity 6000.6.11f1**.
- Design: `docs/GameDesignDocument.pdf` · Plan: `docs/ROADMAP.md` (update step status when finishing one)
- Code structure and rules: `docs/ARCHITECTURE.md`. Read it before changing code.

## Hard rules
- Game rules go in `Assets/IdleAGI/Scripts/Core` (namespace `IdleAGI.Core.*`). It must never
  reference UnityEngine. Unity-specific code goes in `Scripts/Runtime`.
- C# 9 max (Unity's compiler): no file-scoped namespaces, no global usings, no `record`/`init`.
- Every Core change needs NUnit tests in `Assets/IdleAGI/Tests/EditMode`. Before committing, run:
  `dotnet test Tools/CoreTests/IdleAGI.Core.Tests.csproj` (warnings are errors).
  If `dotnet` is missing in a cloud session: `apt-get install -y dotnet-sdk-8.0`.
- Content ids (e.g. `hw.gaming_gpu`) are stored in saves: never rename them without a save migration
  (`SaveData.CurrentVersion` + `SaveMapper`).
- Never edit or commit `Library/`, `Temp/`, `Logs/`, `UserSettings/`.
- Every asset in `Assets/` needs its `.meta` committed. Files created outside Unity get their
  `.meta` generated when the user next opens Unity, and the user commits them.
- Binary assets (images, audio, models) go through Git LFS (see `.gitattributes`).
