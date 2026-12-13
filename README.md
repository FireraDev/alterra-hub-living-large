# Alterra Hub for Living Large

This is an **unofficial prerelease** of the Alterra Hub suite for the original Subnautica on Steam. Field Creators Studios created the original mods and assets. This compatibility port was made with AI assistance from OpenAI Codex and playtested by a human.

[Original FCStudios source and credits](https://github.com/ccgould/FCStudios_SubnauticaMods) · [Official FCStudios asset downloads](https://fcstudioshub.com/subnautica/alterra-hub-version-download-matrix/)

## Install

1. Back up your saves and close the game. Use the original Subnautica on the Living Large branch. This build was tested on Steam game build 83031 (1.22.83031).
2. Install the Windows x64 [BepInEx 5.4.23.3 pack for Subnautica](https://github.com/toebeann/BepInEx.Subnautica/releases) and the original Subnautica (SN), stable build of [Nautilus 1.0.0-pre.53](https://github.com/SubnauticaModding/Nautilus/releases/tag/1.0.0-pre.53).
3. Extract the prerelease's binary ZIP into the game folder so that the six mod folders sit under `BepInEx/plugins`.
4. Download the original packs from the [FCStudios download matrix](https://fcstudioshub.com/subnautica/alterra-hub-version-download-matrix/). From each archive, copy only its `Assets` folder into the corresponding mod folder beneath `BepInEx/plugins`. For example, the Hub bundle should be at `BepInEx/plugins/FCS_AlterraHub/Assets/fcsalterrahubbundle`.
5. For Home Solutions, download [NAudio 1.10.0 from NuGet](https://www.nuget.org/packages/NAudio/1.10.0). Open the downloaded package as a ZIP and copy `lib/net35/NAudio.dll` into `BepInEx/plugins/FCS_HomeSolutions`.
6. Launch the game from Steam. The Alterra Hub PDA opens and closes with F2.

### Restore fullscreen on Windows

Subnautica test launches can leave Unity's display preferences set to windowed mode. If that happens, close the game and check **Steam → Subnautica → Properties → General → Launch Options**. Remove any `-screen-fullscreen 0`, `-screen-width`, or `-screen-height` values left from testing. To request fullscreen on the next launch, use `-screen-fullscreen 1 -window-mode borderless`. [Unity launch options](https://docs.unity3d.com/2019.4/Documentation/Manual/PlayerCommandLineArguments.html)

If Subnautica still starts windowed, use the optional [Windows display reset script](tools/Restore-SubnauticaFullscreen.ps1). Close Subnautica, then run the script in PowerShell under the Windows account you normally use to play. It saves a backup of the four affected settings in your local app data and restores the game's stored display defaults. This operates on the Windows display preferences for Subnautica and requires no reinstall.

## Asset archive versions

| Pack | FCStudios archive tested |
| --- | --- |
| Alterra Hub | 1.0.1.53 |
| Energy Solutions | 1.0.1.108 |
| Storage Solutions | 1.0.1.19 |
| Production Solutions | 1.0.1.108 |
| Life Support Solutions | 1.0.1.12 |
| Home Solutions | 1.0.1.19 |

## Verification

All six packs loaded together on build 83031. A fresh Creative save passed a Remote Storage Unit test after a full game restart, preserving the items and battery charge. Individual devices and migration from Legacy modded saves still need broader testing.

## Build from source

Use the .NET SDK on Windows. Run `dotnet build -c Release -p:RestoreLockedMode=true` against each of the six `.csproj` files starting with `FCS_AlterraHub`. The repository's `NuGet.Config` supplies the package feeds.

The source retains the original [MIT license](LICENSE.txt) and copyright notice. This prerelease links to the original assets and distributes the rebuilt compatibility DLLs.


I am not affiliated at all with FCStudios and this is completely unoffical
