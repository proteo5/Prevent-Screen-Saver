namespace PreventScreenSaver;

public partial class Form1 : Form
{
    private const int ToggleHotkeyId = 1;
    private const int TrayNotificationDurationMs = 2500;

    private readonly Icon idleIcon = TrayIconFactory.CreateIdleIcon();
    private readonly Icon activeIcon = TrayIconFactory.CreateActiveIcon();
    private readonly AppSettingsStore appSettings = AppSettingsStore.Load();
    private readonly DiagnosticsLog diagnosticsLog = new();
    private readonly ScreenSaverProtectionService protectionService = new();
    private readonly StartupRegistrationService startupRegistrationService = new();
    private readonly GlobalHotkeyService hotkeyService = new();
    private readonly Dictionary<string, ToolStripMenuItem> hotkeyMenuItems = new(StringComparer.OrdinalIgnoreCase);
    private readonly System.Windows.Forms.Timer trayClickTimer = new();
    private bool exitRequested;

    public Form1()
    {
        InitializeComponent();
        trayClickTimer.Interval = SystemInformation.DoubleClickTime;
        trayClickTimer.Tick += HandleTrayClickTimerTick;
        InitializeHotkeyMenu();
        EnsureValidHotkeySelection();

        if (appSettings.LastProtectionActive)
        {
            if (!protectionService.StartProtection())
            {
                diagnosticsLog.Write("Startup protection restore failed.");
            }
        }

        UpdateUiState();
        SyncStartupMenuState();
        SyncHotkeyMenuState();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        _ = ApplyHotkeyRegistration(showFailureMessage: true);
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        hotkeyService.Unregister();
        base.OnHandleDestroyed(e);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);

        if (appSettings.StartMinimized)
        {
            HideToTray();
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!exitRequested)
        {
            e.Cancel = true;
            HideToTray();
            return;
        }

        protectionService.StopProtection();
        hotkeyService.Unregister();
        appSettings.LastProtectionActive = false;
        appSettings.Save();
        trayIcon.Visible = false;
        base.OnFormClosing(e);
    }

    private void HandleActivate(object? sender, EventArgs e)
    {
        _ = ActivateProtection(showFailureMessage: true);
    }

    private void HandleDeactivate(object? sender, EventArgs e)
    {
        DeactivateProtection();
    }

    private void HandleOpen(object? sender, EventArgs e)
    {
        ShowFromTray();
    }

    private void HandleExit(object? sender, EventArgs e)
    {
        diagnosticsLog.Write("Application exit requested.");
        exitRequested = true;
        Close();
    }

    private void HandleAbout(object? sender, EventArgs e)
    {
        using AboutForm aboutForm = new();
        ShowDialogCenteredOnMainWindow(aboutForm);
    }

    private void HandleHelp(object? sender, EventArgs e)
    {
        using HelpForm helpForm = new();
        ShowDialogCenteredOnMainWindow(helpForm);
    }

    private void HandleToggleStartWithWindows(object? sender, EventArgs e)
    {
        bool enableStartup = !startWithWindowsToolStripMenuItem.Checked;

        try
        {
            startupRegistrationService.SetEnabled(enableStartup);
            startWithWindowsToolStripMenuItem.Checked = startupRegistrationService.IsEnabled();
            diagnosticsLog.Write(enableStartup ? "Start with Windows enabled." : "Start with Windows disabled.");
        }
        catch (Exception ex)
        {
            diagnosticsLog.Write($"Start with Windows update failed: {ex.Message}");
            MessageBox.Show(
                this,
                "Unable to update the Start with Windows setting.",
                "Prevent Screen Saver",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            SyncStartupMenuState();
        }
    }

    private void HandleMainButtonClick(object? sender, EventArgs e)
    {
        ToggleProtection(showFailureMessage: true);
    }

    private void HandleTrayMouseClick(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left || e.Clicks != 1)
        {
            return;
        }

        trayClickTimer.Stop();
        trayClickTimer.Start();
    }

    private void HandleTrayMouseDoubleClick(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left)
        {
            return;
        }

        trayClickTimer.Stop();
        ToggleProtection(showFailureMessage: true);
    }

    private void HandleTrayClickTimerTick(object? sender, EventArgs e)
    {
        trayClickTimer.Stop();
        ToggleProtection(showFailureMessage: true);
    }

    private void HandleToggleHotkeyEnabled(object? sender, EventArgs e)
    {
        appSettings.HotkeyEnabled = !appSettings.HotkeyEnabled;
        appSettings.Save();
        SyncHotkeyMenuState();

        if (ApplyHotkeyRegistration(showFailureMessage: true))
        {
            diagnosticsLog.Write(appSettings.HotkeyEnabled ? "Hotkey enabled." : "Hotkey disabled.");

            if (appSettings.HotkeyEnabled)
            {
                HotkeyPreset selectedPreset = HotkeyPresets.Resolve(appSettings.HotkeyPresetId);
                ShowTrayNotification("Hotkey enabled", $"Active shortcut: {selectedPreset.DisplayName}.", ToolTipIcon.Info);
            }
            else
            {
                ShowTrayNotification("Hotkey disabled", "Keyboard toggle is turned off.", ToolTipIcon.Info);
            }

            return;
        }

        appSettings.HotkeyEnabled = false;
        appSettings.Save();
        SyncHotkeyMenuState();
    }

    private void HandleSelectHotkeyPreset(object? sender, EventArgs e)
    {
        if (sender is not ToolStripMenuItem selectedItem || selectedItem.Tag is not string presetId)
        {
            return;
        }

        HotkeyPreset selectedPreset = HotkeyPresets.Resolve(presetId);
        HotkeyPreset currentPreset = HotkeyPresets.Resolve(appSettings.HotkeyPresetId);

        if (string.Equals(selectedPreset.Id, currentPreset.Id, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        appSettings.HotkeyPresetId = selectedPreset.Id;
        appSettings.Save();
        SyncHotkeyMenuState();

        if (!appSettings.HotkeyEnabled)
        {
            diagnosticsLog.Write($"Hotkey preset selected (disabled): {selectedPreset.DisplayName}.");
            ShowTrayNotification("Hotkey preset saved", $"Selected {selectedPreset.DisplayName} (currently disabled).", ToolTipIcon.Info);
            return;
        }

        if (ApplyHotkeyRegistration(showFailureMessage: true))
        {
            diagnosticsLog.Write($"Hotkey preset selected: {selectedPreset.DisplayName}.");
            ShowTrayNotification("Hotkey updated", $"New shortcut: {selectedPreset.DisplayName}.", ToolTipIcon.Info);
            return;
        }

        appSettings.HotkeyPresetId = currentPreset.Id;
        appSettings.Save();
        SyncHotkeyMenuState();
        _ = ApplyHotkeyRegistration(showFailureMessage: false);
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == GlobalHotkeyService.WmHotkey && m.WParam.ToInt32() == ToggleHotkeyId)
        {
            diagnosticsLog.Write("Hotkey pressed.");
            ToggleProtection(showFailureMessage: true);
            return;
        }

        base.WndProc(ref m);
    }

    private bool ActivateProtection(bool showFailureMessage)
    {
        if (protectionService.IsProtectionActive)
        {
            return true;
        }

        if (!protectionService.StartProtection())
        {
            diagnosticsLog.Write("Activation failed.");

            if (showFailureMessage)
            {
                ShowActivationFailure();
            }

            UpdateUiState();
            return false;
        }

        appSettings.LastProtectionActive = true;
        appSettings.Save();
        diagnosticsLog.Write("Protection activated.");
        UpdateUiState();
        return true;
    }

    private void DeactivateProtection()
    {
        if (!protectionService.IsProtectionActive)
        {
            return;
        }

        protectionService.StopProtection();
        appSettings.LastProtectionActive = false;
        appSettings.Save();
        diagnosticsLog.Write("Protection deactivated.");
        UpdateUiState();
    }

    private void ToggleProtection(bool showFailureMessage)
    {
        if (protectionService.IsProtectionActive)
        {
            DeactivateProtection();
            return;
        }

        _ = ActivateProtection(showFailureMessage);
    }

    private void InitializeHotkeyMenu()
    {
        RegisterHotkeyMenuItem(hotkeyCtrlAltPToolStripMenuItem, HotkeyPresets.CtrlAltPId);
        RegisterHotkeyMenuItem(hotkeyCtrlShiftF12ToolStripMenuItem, HotkeyPresets.CtrlShiftF12Id);
        RegisterHotkeyMenuItem(hotkeyCtrlShiftF11ToolStripMenuItem, HotkeyPresets.CtrlShiftF11Id);
        RegisterHotkeyMenuItem(hotkeyCtrlShiftF10ToolStripMenuItem, HotkeyPresets.CtrlShiftF10Id);
        RegisterHotkeyMenuItem(hotkeyCtrlShiftF9ToolStripMenuItem, HotkeyPresets.CtrlShiftF9Id);
    }

    private void RegisterHotkeyMenuItem(ToolStripMenuItem menuItem, string presetId)
    {
        menuItem.Tag = presetId;
        hotkeyMenuItems[presetId] = menuItem;
    }

    private void EnsureValidHotkeySelection()
    {
        HotkeyPreset resolvedPreset = HotkeyPresets.Resolve(appSettings.HotkeyPresetId);
        appSettings.HotkeyPresetId = resolvedPreset.Id;
    }

    private void SyncHotkeyMenuState()
    {
        hotkeyEnabledToolStripMenuItem.Checked = appSettings.HotkeyEnabled;

        HotkeyPreset selectedPreset = HotkeyPresets.Resolve(appSettings.HotkeyPresetId);

        foreach ((string presetId, ToolStripMenuItem item) in hotkeyMenuItems)
        {
            item.Checked = string.Equals(presetId, selectedPreset.Id, StringComparison.OrdinalIgnoreCase);
        }
    }

    private bool ApplyHotkeyRegistration(bool showFailureMessage)
    {
        hotkeyService.Unregister();

        if (!appSettings.HotkeyEnabled)
        {
            return true;
        }

        HotkeyPreset selectedPreset = HotkeyPresets.Resolve(appSettings.HotkeyPresetId);

        if (hotkeyService.TryRegister(Handle, ToggleHotkeyId, selectedPreset.Modifiers | HotkeyModifiers.NoRepeat, selectedPreset.Key, out string errorMessage))
        {
            diagnosticsLog.Write($"Hotkey registered: {selectedPreset.DisplayName}.");
            return true;
        }

        diagnosticsLog.Write($"Hotkey registration failed for {selectedPreset.DisplayName}: {errorMessage}");
        ShowTrayNotification(
            "Hotkey unavailable",
            $"Could not register {selectedPreset.DisplayName}. Use tray controls or choose another preset.",
            ToolTipIcon.Warning);

        if (showFailureMessage)
        {
            MessageBox.Show(
                this,
                $"Unable to register hotkey {selectedPreset.DisplayName}.\r\nUse tray menu controls or choose a different preset.",
                "Prevent Screen Saver",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        return false;
    }

    private void UpdateUiState()
    {
        bool protectionActive = protectionService.IsProtectionActive;
        statusValueLabel.Text = protectionActive ? "Active" : "Idle";
        mainActionButton.Text = protectionActive ? "Deactivate" : "Activate";
        activateToolStripMenuItem.Enabled = !protectionActive;
        deactivateToolStripMenuItem.Enabled = protectionActive;
        trayIcon.Icon = protectionActive ? activeIcon : idleIcon;
        trayIcon.Text = protectionActive ? "Prevent Screen Saver - Active" : "Prevent Screen Saver - Idle";
        Text = protectionActive ? "Prevent Screen Saver - Active" : "Prevent Screen Saver - Idle";
    }

    private void ShowActivationFailure()
    {
        MessageBox.Show(
            this,
            "Unable to activate screen saver prevention.",
            "Prevent Screen Saver",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }

    private void HideToTray()
    {
        ShowInTaskbar = false;
        WindowState = FormWindowState.Minimized;
        Hide();
        trayIcon.Visible = true;
    }

    private void ShowFromTray()
    {
        ShowInTaskbar = true;
        Show();
        WindowState = FormWindowState.Normal;
        Activate();
    }

    private void SyncStartupMenuState()
    {
        try
        {
            startWithWindowsToolStripMenuItem.Checked = startupRegistrationService.IsEnabled();
        }
        catch (Exception ex)
        {
            diagnosticsLog.Write($"Startup state read failed: {ex.Message}");
            startWithWindowsToolStripMenuItem.Checked = false;
        }
    }

    private void ShowDialogCenteredOnMainWindow(Form dialog)
    {
        Rectangle hostBounds = RestoreBounds;

        if (Visible && WindowState == FormWindowState.Normal)
        {
            hostBounds = Bounds;
        }

        if (hostBounds.Width <= 0 || hostBounds.Height <= 0)
        {
            Rectangle fallbackArea = Screen.FromPoint(Cursor.Position).WorkingArea;
            hostBounds = new Rectangle(fallbackArea.X, fallbackArea.Y, fallbackArea.Width, fallbackArea.Height);
        }

        Rectangle workingArea = Screen.FromRectangle(hostBounds).WorkingArea;

        int x = hostBounds.X + (hostBounds.Width - dialog.Width) / 2;
        int y = hostBounds.Y + (hostBounds.Height - dialog.Height) / 2;

        x = Math.Max(workingArea.Left, Math.Min(x, workingArea.Right - dialog.Width));
        y = Math.Max(workingArea.Top, Math.Min(y, workingArea.Bottom - dialog.Height));

        dialog.StartPosition = FormStartPosition.Manual;
        dialog.Location = new Point(x, y);
        dialog.ShowDialog(this);
    }

    private void ShowTrayNotification(string title, string message, ToolTipIcon icon)
    {
        trayIcon.BalloonTipTitle = title;
        trayIcon.BalloonTipText = message;
        trayIcon.BalloonTipIcon = icon;
        trayIcon.ShowBalloonTip(TrayNotificationDurationMs);
    }
}
