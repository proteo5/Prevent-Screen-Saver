# Prevent Screen Saver

[![Release](https://img.shields.io/github/v/release/proteo5/Prevent-Screen-Saver?label=release)](https://github.com/proteo5/Prevent-Screen-Saver/releases/latest)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![Platform](https://img.shields.io/badge/platform-Windows-blue)](https://github.com/proteo5/Prevent-Screen-Saver)

Prevent Screen Saver is a lightweight Windows tray app that prevents the screen saver from starting while protection mode is active.

It is designed for cases where you are still working (reading, monitoring, reviewing) but not constantly using the keyboard or mouse.

## Features

- Active or Idle protection mode
- Tray icon that changes by state
- Left-click on tray icon toggles Active or Idle
- Global hotkey toggle with selectable presets from tray menu
- Tray menu actions:
  - Activate
  - Deactivate
  - Open
  - Start with Windows (checked state)
  - Hotkey
  - Help
  - About
  - Exit
- Single-instance enforcement
- Startup/shutdown safety cleanup
- Basic diagnostics logging
- Built-in Help dialog and About dialog

## Download

Get the latest release assets from:

- [Latest Release](https://github.com/proteo5/Prevent-Screen-Saver/releases/latest)

Available artifacts:

- Installer: `PreventScreenSaver-Setup-x64.exe`
- Portable package: `PreventScreenSaver-win-x64.zip`

Recommended for most users: installer package.

## Quick Start

1. Install or extract the app.
2. Launch `PreventScreenSaver.exe`.
3. Left-click the tray icon to toggle between `Active` and `Idle`.
4. Optional: select a keyboard preset from `Tray > Hotkey` and use it to toggle state.
5. Use `Deactivate` from the tray menu to return to normal Windows idle behavior.

Optional:

- Enable `Start with Windows` from the tray menu.
- Open `Help` for usage instructions.

## How It Works

The app uses the Windows API `SetThreadExecutionState` to request an active execution state while protection mode is enabled.

This avoids simulated keyboard or mouse input and keeps behavior explicit and reversible.

## Build From Source

### Requirements

- Windows
- .NET SDK 10+
- [Inno Setup 6](https://jrsoftware.org/isinfo.php) (optional, for installer build)

### Build

```powershell
dotnet build Prevent-Screen-Saver.slnx
```

### Run

```powershell
dotnet run --project src/PreventScreenSaver/PreventScreenSaver.csproj
```

### Publish Portable Package

```powershell
dotnet publish src/PreventScreenSaver/PreventScreenSaver.csproj -c Release -r win-x64 --self-contained true -o artifacts/publish/win-x64
Compress-Archive -Path artifacts/publish/win-x64/* -DestinationPath artifacts/PreventScreenSaver-win-x64.zip -Force
```

Output:

- `artifacts/PreventScreenSaver-win-x64.zip`

### Build Installer (Inno Setup)

Installer script:

- `installer/PreventScreenSaver.iss`

Installer technology:

- Built with [Inno Setup 6](https://jrsoftware.org/isinfo.php) using `ISCC.exe`.

Command:

```powershell
"C:\Program Files (x86)\Inno Setup 6\ISCC.exe" installer\PreventScreenSaver.iss
```

Output:

- `artifacts/installer/PreventScreenSaver-Setup-x64.exe`

## Documentation

- [Implementation Plan](docs/implementation-plan.md)
- [Hotkey Plan (vNext)](docs/hotkey-plan.md)

## Roadmap

- Add startup argument support for background-only launch mode
- Add automated checks and lightweight tests
- Add signed installer/release workflow
- Expand user-facing configuration options

## Current Release Target

- Version: `0.2.0`
- Portable package: `artifacts/PreventScreenSaver-win-x64.zip`
- Installer package: `artifacts/installer/PreventScreenSaver-Setup-x64.exe`

## Contributing

Contributions and feedback are welcome.

For feature requests or bug reports, open an issue in this repository.

## License

This project is licensed under the MIT License.

See [LICENSE](LICENSE).

## Acknowledgements

- Thanks to the [Inno Setup](https://jrsoftware.org/isinfo.php) project for the installer tooling used by this repository.