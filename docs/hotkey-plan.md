# Hotkey Plan (Implemented in v0.2.0)

Status: Completed in version 0.2.0.

## Goal

Allow users to activate and deactivate protection with a global keyboard shortcut, without opening the tray menu.

## Scope

In scope for this version:

- Global hotkey registration at app startup
- Toggle action (Active <-> Idle) from keyboard shortcut
- Safe unregister on shutdown
- User feedback through tray icon state and diagnostics log
- Basic settings for hotkey enable or disable and key combination

Out of scope for this version:

- Multiple custom shortcuts (more than one shortcut)
- In-app hotkey recorder UI with key-capture wizard
- Per-user shortcut profiles
- Localized hotkey help text

## UX Definition

Default behavior:

- Hotkey is enabled by default
- Default combination: Ctrl + Alt + P
- Pressing the shortcut toggles protection state
- Tray icon and tooltip update immediately
- If activation fails, app stays idle and logs the error

Fallback behavior when shortcut cannot be registered:

- App continues running normally
- Tray menu remains fully functional
- Error is logged with reason
- A one-time notification informs user that the shortcut is unavailable

## Technical Design

### 1. Hotkey Service

Create a dedicated service for Windows hotkey lifecycle using RegisterHotKey and UnregisterHotKey.

Responsibilities:

- Register the selected hotkey
- Unregister on disposal and app close
- Expose registration state and error details
- Avoid duplicate registrations

Suggested file:

- src/PreventScreenSaver/GlobalHotkeyService.cs

### 2. Message Handling Integration

Use the existing main form window message loop.

Implementation approach:

- Define a WM_HOTKEY handler in Form1
- Route the event to a single toggle method (new method in Form1)
- Reuse current activate and deactivate paths to avoid logic duplication

### 3. App Settings Extension

Extend persisted settings model with hotkey configuration fields.

Proposed settings fields:

- HotkeyEnabled (bool)
- HotkeyModifiers (int or enum-backed numeric value)
- HotkeyVirtualKey (int)

Default values:

- HotkeyEnabled = true
- Modifiers = Ctrl + Alt
- VirtualKey = P

### 4. Diagnostics and Observability

Log hotkey lifecycle and execution events.

Minimum log entries:

- Hotkey registration success or failure
- Hotkey pressed
- Toggle result (activated, deactivated, activation failed)
- Hotkey unregister on close

## Incremental Implementation Plan

1. Add hotkey constants and settings defaults.
2. Implement GlobalHotkeyService with P/Invoke wrapper.
3. Register shortcut during form startup after settings load.
4. Handle WM_HOTKEY and call unified toggle method.
5. Ensure cleanup on exit and session-ending paths.
6. Add user-facing error notification for registration failure.
7. Add tests for configuration parsing and toggle routing logic where feasible.
8. Run manual validation on Windows with common shortcut-conflict scenarios.

## Validation Matrix

Core scenarios:

1. App idle + hotkey press -> protection becomes active.
2. App active + hotkey press -> protection becomes idle.
3. App minimized to tray + hotkey press -> toggle still works.
4. App start with hotkey enabled -> registration succeeds.
5. App close while registered -> unregister is called cleanly.

Conflict scenarios:

1. Shortcut already in use by another app -> registration fails gracefully.
2. Invalid stored key values in settings -> fallback to default and log warning.

Reliability scenarios:

1. Multiple rapid key presses -> no crash, consistent final state.
2. App restart -> hotkey behavior is restored from settings.

## Risks and Mitigations

Risk 1: Shortcut conflicts with OS or other apps.

- Mitigation: detect registration failure, keep tray controls available, provide clear log and notification.

Risk 2: Incorrect cleanup leaves stale registration behavior.

- Mitigation: centralize unregister in service Dispose and close lifecycle hooks.

Risk 3: Duplicated toggle paths create inconsistent behavior.

- Mitigation: one shared toggle method used by button, tray menu, and hotkey.

## Acceptance Criteria

- User can toggle protection from keyboard without opening tray menu.
- Tray icon, tooltip, and main window state remain synchronized after hotkey toggles.
- App remains stable when registration fails or shortcut is unavailable.
- Hotkey registration and toggles are traceable in diagnostics log.
- No regression in existing tray-based workflow.

## Future Enhancements

- Settings UI to customize shortcut from app interface
- Secondary shortcut for explicit Activate and Deactivate actions
- Import and export settings profile