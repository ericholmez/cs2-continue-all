# Continue All

Continue All helps you get past queued errors in Cities: Skylines II. The **v1.1.0 pre-release** also skips signature building unlock screens automatically during gameplay.

## What it does

- **Queued errors** — Click **CONTINUE ALL** to the left of **CONTINUE** to clear the current queue. Use **CONTINUE** to read errors one at a time. New errors can still appear, and the game logs remain available for troubleshooting.
- **Signature buildings** — In v1.1.0, you can keep playing when one or more signature buildings unlock. The mod skips the unlock screens automatically. It leaves building requirements, milestones, park level-ups and other game dialogs alone.

## Downloads

- [Stable v1.0.1 on Paradox Mods](https://mods.paradoxplaza.com/mods/170296/Windows) includes the error dialog button.
- [Pre-release v1.1.0 on GitHub](https://github.com/ericholmez/cs2-continue-all/releases/tag/v1.1.0) includes both features. In-game verification is pending.

For a manual install, close the game and disable the Paradox copy in your active playset. Extract the ZIP into `%USERPROFILE%\AppData\LocalLow\Colossal Order\Cities Skylines II\Mods`. The two DLLs should be inside the `CS2ContinueAll` subfolder. To switch back, remove that subfolder and re-enable the Paradox copy.

## Compatibility

- **v1.1.0** built for Cities: Skylines II 1.7.0f1 on Windows.
- **v1.0.1:** Verified with Cities: Skylines II 1.7.0f1 (Park Adventures update).
- **v1.0.0:** Tested with Cities: Skylines II 1.6.4f1.

The error button requires the English game UI. Signature building skipping uses the game's UI system and does not depend on translated button text. No mod dependencies.

## Changelog

### v1.1.0 (pre-release)

- Automatically skip signature building unlock screens during gameplay, including multiple unlocks at once.
- Keep the existing **CONTINUE ALL** button for queued errors.

### v1.0.1

- Verified compatibility with CS2 1.7.0f1.
- Recompiled against updated game assemblies.
- No functional changes required.

## Build from source on Windows

Install the .NET SDK and the Cities: Skylines II modding toolchain from **Options → Modding**. Reopen PowerShell in this repository. The build uses the game's managed assemblies, Unity mod project and mod postprocessor from the toolchain environment.

```powershell
dotnet build .\CS2ContinueAll.csproj -c Release
```

The build writes `CS2ContinueAll.dll` and `CS2ContinueAll_win_x86_64.dll` to `bin\Release\netstandard2.1`. Use both files for a manual install.
