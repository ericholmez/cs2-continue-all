# Continue All

Continue All is a Cities: Skylines II mod that adds a **CONTINUE ALL** button immediately to the left of **CONTINUE** on supported English error dialogs. The new button clears the errors currently queued. **CONTINUE** dismisses one dialog at a time. New errors can still appear, and the game logs remain available for troubleshooting.

## Compatibility

- **v1.0.1:** Verified with Cities: Skylines II 1.7.0f1 (Park Adventures update).
- **v1.0.0:** Tested with Cities: Skylines II 1.6.4f1.

Supports the English game UI. No mod dependencies.

[Download on Paradox Mods](https://mods.paradoxplaza.com/mods/170296/Windows)

## Changelog

### v1.0.1

- Verified compatibility with CS2 1.7.0f1.
- Recompiled against updated game assemblies.
- No functional changes required.

## Build from source on Windows

Install the .NET SDK and open PowerShell in this repository. Set `$gameFolder` to the Steam or Microsoft Store installation folder containing `Cities2.exe`.

```powershell
$gameFolder = 'C:\Program Files (x86)\Steam\steamapps\common\Cities Skylines II'
$managed = Join-Path $gameFolder 'Cities2_Data\Managed'
dotnet build .\CS2ContinueAll.csproj -c Release "-p:CS2ManagedDir=$managed"
```

The build reads the game assemblies from your local installation and produces `bin\Release\netstandard2.1\CS2ContinueAll.dll`. For local testing, copy it into a `CS2ContinueAll` subfolder under `%USERPROFILE%\AppData\LocalLow\Colossal Order\Cities Skylines II\Mods` while the game is closed.
