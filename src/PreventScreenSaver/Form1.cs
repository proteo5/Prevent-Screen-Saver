namespace PreventScreenSaver;

public partial class Form1 : Form
{
    private readonly Icon idleIcon = TrayIconFactory.CreateIdleIcon();
    private readonly Icon activeIcon = TrayIconFactory.CreateActiveIcon();
    private readonly AppSettingsStore appSettings = AppSettingsStore.Load();
    private readonly DiagnosticsLog diagnosticsLog = new();
    private readonly ScreenSaverProtectionService protectionService = new();
    private readonly StartupRegistrationService startupRegistrationService = new();
    private bool exitRequested;

    public Form1()
    {
        InitializeComponent();

        if (appSettings.LastProtectionActive)
        {
            if (!protectionService.StartProtection())
            {
                diagnosticsLog.Write("Startup protection restore failed.");
            }
        }

        UpdateUiState();
        SyncStartupMenuState();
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
        appSettings.LastProtectionActive = false;
        appSettings.Save();
        trayIcon.Visible = false;
        base.OnFormClosing(e);
    }

    private void HandleActivate(object? sender, EventArgs e)
    {
        if (!protectionService.StartProtection())
        {
            diagnosticsLog.Write("Activation failed.");
            ShowActivationFailure();
            UpdateUiState();
            return;
        }

        appSettings.LastProtectionActive = true;
        appSettings.Save();
        diagnosticsLog.Write("Protection activated.");
        UpdateUiState();
    }

    private void HandleDeactivate(object? sender, EventArgs e)
    {
        protectionService.StopProtection();
        appSettings.LastProtectionActive = false;
        appSettings.Save();
        diagnosticsLog.Write("Protection deactivated.");
        UpdateUiState();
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

    private void HandleTrayDoubleClick(object? sender, EventArgs e)
    {
        ShowFromTray();
    }

    private void HandleMainButtonClick(object? sender, EventArgs e)
    {
        if (protectionService.IsProtectionActive)
        {
            HandleDeactivate(sender, e);
            return;
        }

        HandleActivate(sender, e);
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
}
