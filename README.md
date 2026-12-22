# Continue All

Continue All adds a **CONTINUE ALL** button to two types of Cities: Skylines II pop-ups. You decide when to clear each queue. Nothing is dismissed automatically.

## How it works

| Screen | Dismiss one | Dismiss the current queue |
| --- | --- | --- |
| Signature building unlocked | **OK** | **CONTINUE ALL** beside **OK** |
| Error dialog | **CONTINUE** | **CONTINUE ALL** beside **CONTINUE** |

Each button clears only its own queue. If another signature building unlocks later, its screen appears as usual. Building requirements, milestone screens, park level-ups and game logs are unchanged.

## Download v1.2.0

Subscribe on [Paradox Mods](https://mods.paradoxplaza.com/mods/170296/Windows) or [download the Windows ZIP from GitHub](https://github.com/ericholmez/cs2-continue-all/releases/download/v1.2.0/ContinueAll-v1.2.0-Windows.zip). Use one installation at a time.

To see the signature building button, keep **Show Unlock Popups** enabled in the game's interface settings.

## Manual installation on Windows

1. Close the game and disable the Paradox copy of Continue All in your active playset.
2. If you installed the v1.1.0 pre-release, remove its two DLLs from the manual install folder first.
3. Extract the v1.2.0 ZIP into `%USERPROFILE%\AppData\LocalLow\Colossal Order\Cities Skylines II\Mods`. Replace the previous manual DLL if prompted. You should have one file at `Mods\CS2ContinueAll\CS2ContinueAll.dll`.

To switch to Paradox Mods, remove the manual copy and re-enable Continue All in your playset.

## Compatibility

Built for Cities: Skylines II 1.7.0f1 on Windows. The error button requires the English game UI. The signature building button uses the panel layout and displays its label in English. No mod dependencies.

## Changelog

### v1.2.0

- Added a dedicated **CONTINUE ALL** button beside **OK** on signature building unlock screens.
- **OK** dismisses one screen. **CONTINUE ALL** clears the current batch. Future unlocks still appear.
- The existing error button works independently.

### v1.0.1

- Verified compatibility with CS2 1.7.0f1 and recompiled against updated game assemblies.

### v1.0.0

- Added the error dialog button for CS2 1.6.4f1.

## Build from source on Windows

Install the .NET SDK and open PowerShell in this repository. Set `$gameFolder` to the installation folder containing `Cities2.exe`.

```powershell
$gameFolder = 'C:\Program Files (x86)\Steam\steamapps\common\Cities Skylines II'
$managed = Join-Path $gameFolder 'Cities2_Data\Managed'
dotnet build .\CS2ContinueAll.csproj -c Release "-p:CS2ManagedDir=$managed"
```

The build produces `bin\Release\netstandard2.1\CS2ContinueAll.dll`. Only this DLL is needed.
