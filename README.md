# Atomic Overload for IRON NEST

Atomic Overload expands the ATMC shell's blast radius from 3 km to **15 km**. Press **O** to switch friendly fire on or off. Other shell types, requisition costs and damage values stay unchanged.

[Download AtomicOverload-1.3.0.zip](https://github.com/IronNestPlayer/Iron-Nest-Atomic-Overload/raw/main/downloads/AtomicOverload-1.3.0.zip)

ZIP SHA-256 `89ffc52cf2aa3c0909fcf21b8cb436b6d61c8b38b27ee1a030c3a5ab8e48b1c0`

## Installation

1. Install MelonLoader for IRON NEST and launch the game once. This build targets MelonLoader 0.7.5 x64 on Windows.
2. Close the game. In Steam, select **Manage → Browse local files**.
3. Extract the release ZIP and copy `Mods/IronNest.AtomicOverload.dll` into the game's `Mods` folder. Replace any previous version and keep backups outside that folder.
4. Launch the game. To uninstall, close the game and remove the DLL.

## Friendly fire

| Mode | ATMC behaviour |
| --- | --- |
| OFF (default) | Excludes units marked as allies, including spotters. If the role check fails, the mod skips the impact. |
| ON | Uses the game's original targeting rules, allowing allied casualties. |

Press the letter **O** with the game focused. A banner displays the selected mode for three seconds. The setting carries over between missions and resets to OFF on restart.

**The setting at impact counts.** A change applies even to shells already in flight. For Betray Castile, switch friendly fire on before impact. The mod leaves mission objectives, scripted deaths and ending requirements unchanged.

## Troubleshooting and builds

Check `MelonLoader/Latest.log` for Atomic Overload messages. Large impacts may cause a brief pause. When reporting issues, include the mission, friendly fire setting and relevant log lines.

Build from the folder containing `AtomicOverload.csproj` using the .NET 6 SDK and your local game and MelonLoader assemblies.

```powershell
dotnet build -c Release -p:GameDir="C:\Program Files (x86)\Steam\steamapps\common\Iron Nest Heavy Turret Simulator"
```

Unofficial fan mod by V1_Enigma.

