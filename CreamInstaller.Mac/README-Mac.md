# CreamInstaller — macOS Port

A native macOS port of CreamInstaller 5.2.0.0, built with **Avalonia** (.NET 8).
The original Windows/WinForms project in `../CreamInstaller/` is untouched.

## Run it

```sh
# Install the .NET 8 SDK once (if you don't have it)
brew install --cask dotnet-sdk      # or: https://dotnet.microsoft.com/download

./build-mac.sh                      # builds Release and bundles CreamInstaller.app
open dist/CreamInstaller.app
```

Or run directly without bundling:

```sh
dotnet run --project CreamInstaller.Mac -c Release
```

Data (cache, logs, SteamCMD) lives in:
`~/Library/Application Support/CreamInstaller/`

## What's ported

| Area | Windows | macOS port |
|---|---|---|
| UI | WinForms | Avalonia (dark/light, custom game tree with Proxy/Extra Protection controls) |
| Steam discovery | Registry `HKCU\Software\Valve\Steam` | `~/Library/Application Support/Steam` (+ `~/.steam`), `libraryfolders.vdf` + `.acf` |
| SteamCMD | `steamcmd.zip` (Windows) | `steamcmd_osx.tar.gz`, extracted with execute bits, space-safe args |
| Epic discovery | Registry `AppDataPath` | `~/Library/Application Support/Epic/EpicGamesLauncher/Data/Manifests` + Heroic (`~/Library/Application Support/heroic`) |
| Ubisoft | Registry installs | Folder scan (`~/Games/Ubisoft…`) — no native Mac client exists |
| Paradox | Registry `LauncherInstallation` | `~/Library/Application Support/Paradox Interactive/Launcher v2` |
| Executable detection | `GetBinaryType` P/Invoke | PE/Mach-O/ELF header sniffing (`.exe`, `.app` bundles, Mach-O binaries) |
| Paths | `\` joins, `C:\ProgramData` | `Path.Combine`, `~/Library/Application Support/CreamInstaller` |
| Unlocker DLLs | Embedded (CreamAPI/SmokeAPI/ScreamAPI/Koaloader/Uplay) | Same embedded payloads, linked from the Windows tree |
| Shell actions | Explorer / Notepad++ / cmd | `open`, TextEdit |
| Self-update | `updater.cmd` + TASKKILL | `updater.sh`: waits for exit, swaps `.app`/binary, relaunches |

All scanning, DLC gathering (Steam Store + SteamCMD Web API + SteamCMD.exe),
config generation, install/uninstall, settings, themes, and the debug/test-game
tools are ported.

## Important limitation — read this

The unlockers themselves (**CreamAPI, SmokeAPI, ScreamAPI, Koaloader, Uplay
unlockers**) are **Windows DLLs**. They only take effect inside a Windows game
process — i.e. games running under **Wine/CrossOver/Heroic (Wine)** on your Mac,
or Windows games installed via a compatibility layer.

* **Native macOS Steam games will be scanned and listed** (great for browsing
  DLC), and the installer will write the unlocker files next to the game binary,
  but a native Mach-O game will **ignore** a `winmm.dll` proxy — it doesn't load
  Windows DLLs. For native games, DLC unlocking would need native unlocker
  binaries, which don't exist upstream yet.
* **Wine/CrossOver/Heroic-Wine Windows games work fully**: the proxy-DLL and
  DLL-replacement installs land in the Wine prefix's game directory exactly as
  on Windows.

In short: expect full functionality for Windows games played via Wine/CrossOver
or Heroic, and browse-only (plus file placement) for native Mac games.

## Build details

* Target: `net8.0`, Avalonia 11.2 (`Avalonia.Desktop`, Fluent theme, Inter font)
* Packages: `Gameloop.Vdf*`, `Newtonsoft.Json`
* Embedded unlocker DLLs are linked from `../CreamInstaller/Resources/` with
  matching logical names, so both builds share one copy of the payloads.
* `build-mac.sh` publishes a self-contained `osx-arm64` app and wraps it in
  `dist/CreamInstaller.app` (ad-hoc signed; right-click → Open on first launch
  to bypass Gatekeeper, or run `xattr -dr com.apple.quarantine dist/CreamInstaller.app`).
