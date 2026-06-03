# Implementation Plan

## Objective

Create a Windows desktop application that prevents the screen saver from starting while the user intentionally enables protection mode, without turning off the screen saver in system settings.

## Functional Requirement

The application must keep Windows from entering screen-saver behavior during periods when the user is present but not providing keyboard or mouse input.

## Constraints

- Windows only
- Desktop application
- Simple installation for regular users
- Low CPU and memory usage
- No intrusive fake input unless strictly necessary

## Options Considered

### Option 1: Simulate keyboard input

Description:

Send periodic key events such as a harmless modifier key.

Pros:

- easy to understand
- often works in simple scenarios

Cons:

- can interfere with the focused application
- may produce unintended side effects
- can be blocked or treated differently by some environments
- less clean than using a Windows power-management API

Assessment:

Not recommended as the primary design.

### Option 2: Simulate mouse movement

Description:

Move the cursor slightly and return it to the original position, or simulate mouse events.

Pros:

- conceptually simple
- often prevents idle detection

Cons:

- visible cursor movement is poor UX
- can disturb user work
- can interact badly with full-screen or precision workflows
- may still be unreliable across environments

Assessment:

Not recommended as the primary design.

### Option 3: Use `SetThreadExecutionState`

Description:

Use the Windows API to inform the operating system that the system should remain in an active execution state while the app is enabled.

Pros:

- native Windows approach
- cleaner than simulating user input
- no cursor movement or keystroke side effects
- appropriate for a background utility

Cons:

- requires Windows API interop
- behavior must be validated specifically against screen saver scenarios

Assessment:

Recommended first approach.

### Option 4: Other media-style activity patterns

Description:

Rely on behavior similar to how some media applications suppress idle transitions while content is playing.

Pros:

- conceptually aligned with existing Windows behavior

Cons:

- not general enough for a simple utility
- can depend on application category and media state
- not appropriate as the direct implementation model here

Assessment:

Useful only as reference behavior, not as the app design.

## Recommended Solution

Build the first version around `SetThreadExecutionState` and expose a very small UI that toggles the protection state.

Implementation idea:

- inactive mode: no execution-state request is held
- active mode: the app periodically renews or maintains the execution-state request as needed
- shutdown path: release protection and exit cleanly

## Proposed Application Structure

### 1. Desktop UI

Responsibilities:

- show current status
- let the user start and stop protection
- minimize to tray
- update tray icon to reflect current state: idle or active
- expose tray context menu actions: Activate, Deactivate, Start with Windows, Help, About, Exit
- exit cleanly

UI choice:

- Windows Forms for the MVP

### 2. Protection Service

Responsibilities:

- manage the active or inactive lifecycle
- call the Windows API wrapper
- expose a simple interface to the UI layer

Example responsibilities only, not final API:

- `StartProtection()`
- `StopProtection()`
- `IsProtectionActive`

### 3. Windows API Wrapper

Responsibilities:

- isolate P/Invoke code
- centralize execution-state flags
- make testing and future changes easier

### 4. Settings

Possible later settings:

- launch at Windows startup
- start minimized
- remember last active state

## MVP Scope

The MVP should include only the essentials:

- basic desktop window
- one toggle action: start or stop prevention
- visible status label
- tray icon with two clear visual states: idle and active
- tray context menu: Activate, Deactivate, Start with Windows, Help, About, Exit
- single-instance app guard
- startup and shutdown cleanup behavior
- clear activation failure feedback
- minimal persistent settings (start minimized, optional last state)
- basic diagnostics log
- synchronized visual status between tray icon and main window
- clean shutdown

## MVP Operational Details

- If protection is inactive, the idle tray icon is displayed and Deactivate is disabled in the tray menu.
- If protection is active, the active tray icon is displayed and Activate is disabled in the tray menu.
- Start with Windows is exposed as a checked tray item and synchronized with the current-user Run key.
- Help opens a built-in usage manual dialog.
- About opens project information and repository link.
- Exit always stops protection first, then closes the app.
- If activation fails, the app remains inactive and surfaces a visible error message.
- The app must enforce single-instance mode and focus the existing instance when possible.
- On app exit, logoff, or shutdown, protection is always stopped as part of cleanup.
- Main window status text and tray icon state must always match.

## Deferred Features

These should wait until the core behavior is proven:

- auto-enable based on app detection
- scheduling rules
- per-monitor or session awareness
- enterprise policy integration
- localization
- advanced telemetry or logging UI

## Validation Plan

The implementation should be tested with the screen saver enabled in Windows.

Minimum validation scenarios:

1. App inactive: screen saver starts normally after idle timeout.
2. App active: screen saver does not start after the same idle period.
3. App deactivated: normal idle behavior returns.
4. App closed while active: protection ends cleanly.
5. App minimized to tray while active: protection continues.

## Technical Risks

### Risk 1: Screen saver behavior may differ from display sleep behavior

Impact:

The chosen API may affect some idle behaviors differently than expected.

Mitigation:

- test explicitly against screen saver activation, not only monitor sleep
- keep a fallback strategy available if needed

### Risk 2: Improper cleanup on exit

Impact:

Protection may remain active longer than intended or behavior may become inconsistent.

Mitigation:

- centralize lifecycle handling
- stop protection on application exit and session-ending events

### Risk 3: Overcomplicating the first version

Impact:

Implementation slows down before the core behavior is proven.

Mitigation:

- keep the MVP intentionally small
- defer nonessential features until after validation

## Build Plan

1. Create a .NET Windows desktop project.
2. Use Windows Forms for the first implementation.
3. Add single-instance guard at startup.
4. Add a protection service and Windows API wrapper.
5. Build a small form with status and start/stop controls.
6. Add tray behavior with state icon and Activate, Deactivate, Start with Windows, Help, About, Exit menu.
7. Add minimal settings persistence (start minimized, optional last state).
8. Add diagnostics logging and user-facing activation error feedback.
9. Implement cleanup for app close and session-ending events.
10. Test on a Windows machine with screen saver enabled.
11. Package the application for installation.

## Open Decisions

These decisions can be finalized when implementation starts:

- whether an input-simulation fallback should exist in version 1 or later

Resolved:

- installer technology: Inno Setup 6 script at `installer/PreventScreenSaver.iss`
- auto-start support: implemented via current-user Run key and tray checked menu item

## Next Version Focus

- Global hotkey support is planned as the next iteration to allow Activate or Deactivate without opening the tray menu.
- Detailed execution plan: `docs/hotkey-plan.md`