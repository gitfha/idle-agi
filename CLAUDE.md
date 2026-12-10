# Notes for Claude

- This is a Unity project (C#). Scripts go under `Assets/Scripts/`.
- Never edit or commit `Library/`, `Temp/`, `Logs/`, `UserSettings/` (gitignored).
- Every asset in `Assets/` needs its `.meta` file committed alongside it; when creating a new file
  without Unity open, it's fine to leave out the `.meta` — Unity generates it on next open.
- Binary assets (images, audio, models) go through Git LFS (see `.gitattributes`).
