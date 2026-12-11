# idle-agi

A portrait pixel-art idle clicker about growing an AI lab. Unity 6000.6.11f1.

- Design: [docs/GameDesignDocument.pdf](docs/GameDesignDocument.pdf)
- Roadmap: [docs/ROADMAP.md](docs/ROADMAP.md)
- Architecture: [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md)

## Opening it in Unity
1. Install [Git LFS](https://git-lfs.com) once: `git lfs install`
2. Clone this repo.
3. In **Unity Hub** → **Projects** → **Add** → **Add project from disk** → pick this folder.
4. Open with Unity 6000.6.11f1. Open `Assets/IdleAGI/Main.unity`, choose a portrait Game view (e.g. 1080×1920), and press Play.
5. Tap the glowing neuron. Buy a Pocket Calculator for 15 FLOP, then go to Research to hire a Grad Student for 50 FLOP. At 4 RP learn Perceptron and check that taps now give 2 FLOP. Look for an amber model and listen for a rising chime.
6. Stop and restart Play to verify the save. After at least a minute away with a generator, collect the offline report. The Lab tab includes sound, vibration, notation, save and reset controls. Reset erases local progress after a second press.

## Checks
- Unity Editor → Window → General → Test Runner → EditMode → Run All.
- .NET 8 core and portable UI checks: `dotnet test Tools/CoreTests/IdleAGI.Core.Tests.csproj`.
- Starter balance benchmark: `dotnet run --project Tools/Balance -c Release`.
