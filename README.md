# Prevent Screen Saver

Prevent Screen Saver is a Windows desktop utility that keeps the screen saver from starting while the user is still actively working, even if they are not touching the keyboard or mouse.

The goal is to prevent interruptions without permanently disabling the screen saver in Windows settings.

## Problem

Windows can start the screen saver after a period of keyboard and mouse inactivity even when the user is still present and focused on work.

Common cases include:

- reading or reviewing long documents
- watching dashboards or logs
- monitoring a build, upload, or automation task
- following training, tutorials, or reference material without interacting continuously

This project aims to provide a lightweight desktop application that temporarily prevents the screen saver from starting while the app is active.

## Project Status

This project has a working MVP implementation.

- status: MVP implemented and packaged
- target platform: Microsoft Windows
- stack: .NET with C#
- chosen UI: Windows Forms

## Goals

- Prevent the screen saver from starting while the app is active.
- Do not require the user to disable the screen saver globally.
- Keep the app simple for regular Windows users.
- Make activation and deactivation explicit.
- Keep system impact low.

## Non-Goals

- permanently changing the user's Windows screen saver settings
- pretending the user is active when the app is not explicitly enabled
- remote administration or enterprise policy management in the first version
- broad cross-platform support

## Recommended Technical Direction

The recommended first implementation is a .NET desktop app that uses the Windows API through `SetThreadExecutionState` instead of simulating keyboard strokes or mouse movement.

Why this is the preferred approach:

- It is more direct and more reliable than fake input.
- It avoids unwanted cursor movement or accidental keystrokes.
- It better matches the intent of telling Windows the system should remain in an active execution state.
- It keeps the first version simpler and safer.

Simulating input should only be considered as a fallback if real-world testing shows that `SetThreadExecutionState` does not consistently prevent the screen saver in the target scenarios.

## Proposed MVP Features

- Start or stop prevention manually.
- Show current state clearly: active or inactive.
- System tray icon that changes by state:
	- idle or inactive mode icon
	- active protection mode icon
- Tray context menu with:
	- Activate
	- Deactivate
	- Start with Windows (checked state)
	- Help
	- About
	- Exit
- Minimize to tray.
- Safe exit that restores normal behavior.

## Additional MVP Essentials

- Single-instance app enforcement to avoid duplicate tray icons and conflicting states.
- Startup and shutdown cleanup safety:
  - stop protection on normal close
  - stop protection on logoff or shutdown events
- Clear failure feedback when activation fails:
  - keep app in idle state
  - show a visible message from tray or main window
- Minimal persistent settings only:
  - start minimized
  - optionally remember last chosen state on startup (default off)
- Basic diagnostics log for activation, deactivation, and error events.
- Visual trust cues:
  - main window status and tray icon must always stay synchronized

## Suggested Product Behavior

When the user activates the app:

1. The app enters protection mode.
2. It signals Windows that the system should remain active.
3. The screen saver should not start while protection mode remains enabled.

When the user deactivates the app or closes it:

1. Protection mode ends.
2. Windows returns to its normal idle behavior.
3. The screen saver can start again based on the system configuration.

## Suggested Architecture

For the first version, keep the architecture small:

- UI layer: Windows Forms desktop interface
- Application service: manages active or inactive protection state
- Windows integration layer: wraps calls to the Windows power and execution-state APIs
- Settings layer: stores optional user preferences such as launch at startup

## UI Recommendation

Windows Forms is the selected UI framework for the MVP.

Reasoning:

- It is fast to implement for a compact utility.
- It supports tray icon and context menu patterns directly.
- It keeps the first release simple and maintainable.

## Initial Delivery Plan

1. Define the technical approach and requirements.
2. Create the .NET desktop project.
3. Implement single-instance app startup guard.
4. Implement a small service for screen-saver prevention.
5. Build a minimal UI with an activate/deactivate control.
6. Add tray support with state-based icon and Activate, Deactivate, Exit menu.
7. Add cleanup on app close and OS session-ending events.
8. Add basic diagnostics logging and clear activation failure messages.
9. Test behavior on Windows with the screen saver enabled.
10. Package the application for regular installation.

## Documentation In This Repository

- [docs/implementation-plan.md](docs/implementation-plan.md): technical analysis and build plan

## Installation

Two options are available:

- Portable package (zip)
- Windows installer via Inno Setup 6

### Portable package

Current package output:

- `artifacts/PreventScreenSaver-win-x64.zip`

Inside the package, launch:

- `PreventScreenSaver.exe`

To generate the package again:

```powershell
dotnet publish src/PreventScreenSaver/PreventScreenSaver.csproj -c Release -r win-x64 --self-contained true -o artifacts/publish/win-x64
```

### Inno Setup installer (Windows)

Installer script:

- `installer/PreventScreenSaver.iss`

Build steps:

1. Publish the app files:

```powershell
dotnet publish src/PreventScreenSaver/PreventScreenSaver.csproj -c Release -r win-x64 --self-contained true -o artifacts/publish/win-x64
```

2. Build the installer with Inno Setup compiler:

```powershell
"C:\Program Files (x86)\Inno Setup 6\ISCC.exe" installer\PreventScreenSaver.iss
```

Installer output:

- `artifacts/installer/PreventScreenSaver-Setup-x64.exe`

## Quick Usage

1. Start the app (it runs in the tray).
2. Right-click the tray icon and select `Activate`.
3. Confirm icon and status switch to active mode.
4. Select `Deactivate` to return to normal Windows idle behavior.
5. Optional: enable `Start with Windows` from the tray menu.
6. Open `Help` for the built-in usage guide and `About` for project details.

## Development Notes

Planned development stack:

- .NET SDK
- C#
- Windows desktop UI framework
- Windows API interop where required

## Roadmap

- Add startup argument support (for future background-only launch modes)
- Add automated checks and lightweight tests
- Add signed installer/release workflow
- Improve user-facing configuration options

## Contributing

Contributions are not defined yet. Once the first application structure exists, this repository can add contribution guidelines and development setup steps.

## License

This project is licensed under the MIT License. See [LICENSE](LICENSE).