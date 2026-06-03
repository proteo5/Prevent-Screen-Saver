namespace PreventScreenSaver;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private Label statusLabel = null!;
    private Label statusValueLabel = null!;
    private Button mainActionButton = null!;
    private NotifyIcon trayIcon = null!;
    private ContextMenuStrip trayContextMenuStrip = null!;
    private ToolStripMenuItem activateToolStripMenuItem = null!;
    private ToolStripMenuItem deactivateToolStripMenuItem = null!;
    private ToolStripMenuItem openToolStripMenuItem = null!;
    private ToolStripMenuItem startWithWindowsToolStripMenuItem = null!;
    private ToolStripMenuItem hotkeyToolStripMenuItem = null!;
    private ToolStripMenuItem hotkeyEnabledToolStripMenuItem = null!;
    private ToolStripSeparator hotkeySeparatorToolStripMenuItem = null!;
    private ToolStripMenuItem hotkeyCtrlAltPToolStripMenuItem = null!;
    private ToolStripMenuItem hotkeyCtrlShiftF12ToolStripMenuItem = null!;
    private ToolStripMenuItem hotkeyCtrlShiftF11ToolStripMenuItem = null!;
    private ToolStripMenuItem hotkeyCtrlShiftF10ToolStripMenuItem = null!;
    private ToolStripMenuItem hotkeyCtrlShiftF9ToolStripMenuItem = null!;
    private ToolStripSeparator startWithWindowsSeparatorToolStripMenuItem = null!;
    private ToolStripMenuItem helpToolStripMenuItem = null!;
    private ToolStripMenuItem aboutToolStripMenuItem = null!;
    private ToolStripSeparator traySeparatorToolStripMenuItem = null!;
    private ToolStripMenuItem exitToolStripMenuItem = null!;

    /// <summary>
    ///  Required designer variable.
    /// </summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            trayClickTimer.Stop();
            trayClickTimer.Dispose();
            hotkeyService.Dispose();
            idleIcon.Dispose();
            activeIcon.Dispose();
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        trayContextMenuStrip = new ContextMenuStrip(components);
        activateToolStripMenuItem = new ToolStripMenuItem();
        deactivateToolStripMenuItem = new ToolStripMenuItem();
        openToolStripMenuItem = new ToolStripMenuItem();
        startWithWindowsToolStripMenuItem = new ToolStripMenuItem();
        hotkeyToolStripMenuItem = new ToolStripMenuItem();
        hotkeyEnabledToolStripMenuItem = new ToolStripMenuItem();
        hotkeySeparatorToolStripMenuItem = new ToolStripSeparator();
        hotkeyCtrlAltPToolStripMenuItem = new ToolStripMenuItem();
        hotkeyCtrlShiftF12ToolStripMenuItem = new ToolStripMenuItem();
        hotkeyCtrlShiftF11ToolStripMenuItem = new ToolStripMenuItem();
        hotkeyCtrlShiftF10ToolStripMenuItem = new ToolStripMenuItem();
        hotkeyCtrlShiftF9ToolStripMenuItem = new ToolStripMenuItem();
        startWithWindowsSeparatorToolStripMenuItem = new ToolStripSeparator();
        helpToolStripMenuItem = new ToolStripMenuItem();
        aboutToolStripMenuItem = new ToolStripMenuItem();
        traySeparatorToolStripMenuItem = new ToolStripSeparator();
        exitToolStripMenuItem = new ToolStripMenuItem();
        trayIcon = new NotifyIcon(components);
        statusLabel = new Label();
        statusValueLabel = new Label();
        mainActionButton = new Button();
        trayContextMenuStrip.SuspendLayout();
        SuspendLayout();

        trayContextMenuStrip.Items.AddRange(new ToolStripItem[] { activateToolStripMenuItem, deactivateToolStripMenuItem, openToolStripMenuItem, startWithWindowsSeparatorToolStripMenuItem, startWithWindowsToolStripMenuItem, hotkeyToolStripMenuItem, helpToolStripMenuItem, aboutToolStripMenuItem, traySeparatorToolStripMenuItem, exitToolStripMenuItem });
        trayContextMenuStrip.Name = "trayContextMenuStrip";
        trayContextMenuStrip.Size = new Size(181, 192);

        activateToolStripMenuItem.Name = "activateToolStripMenuItem";
        activateToolStripMenuItem.Size = new Size(152, 22);
        activateToolStripMenuItem.Text = "Activate";
        activateToolStripMenuItem.Click += HandleActivate;

        deactivateToolStripMenuItem.Name = "deactivateToolStripMenuItem";
        deactivateToolStripMenuItem.Size = new Size(152, 22);
        deactivateToolStripMenuItem.Text = "Deactivate";
        deactivateToolStripMenuItem.Click += HandleDeactivate;

        openToolStripMenuItem.Name = "openToolStripMenuItem";
        openToolStripMenuItem.Size = new Size(180, 22);
        openToolStripMenuItem.Text = "Open";
        openToolStripMenuItem.Click += HandleOpen;

        startWithWindowsToolStripMenuItem.Name = "startWithWindowsToolStripMenuItem";
        startWithWindowsToolStripMenuItem.Size = new Size(180, 22);
        startWithWindowsToolStripMenuItem.Text = "Start with Windows";
        startWithWindowsToolStripMenuItem.Click += HandleToggleStartWithWindows;

        hotkeyToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { hotkeyEnabledToolStripMenuItem, hotkeySeparatorToolStripMenuItem, hotkeyCtrlAltPToolStripMenuItem, hotkeyCtrlShiftF12ToolStripMenuItem, hotkeyCtrlShiftF11ToolStripMenuItem, hotkeyCtrlShiftF10ToolStripMenuItem, hotkeyCtrlShiftF9ToolStripMenuItem });
        hotkeyToolStripMenuItem.Name = "hotkeyToolStripMenuItem";
        hotkeyToolStripMenuItem.Size = new Size(180, 22);
        hotkeyToolStripMenuItem.Text = "Hotkey";

        hotkeyEnabledToolStripMenuItem.Name = "hotkeyEnabledToolStripMenuItem";
        hotkeyEnabledToolStripMenuItem.Size = new Size(175, 22);
        hotkeyEnabledToolStripMenuItem.Text = "Enabled";
        hotkeyEnabledToolStripMenuItem.Click += HandleToggleHotkeyEnabled;

        hotkeySeparatorToolStripMenuItem.Name = "hotkeySeparatorToolStripMenuItem";
        hotkeySeparatorToolStripMenuItem.Size = new Size(172, 6);

        hotkeyCtrlAltPToolStripMenuItem.Name = "hotkeyCtrlAltPToolStripMenuItem";
        hotkeyCtrlAltPToolStripMenuItem.Size = new Size(175, 22);
        hotkeyCtrlAltPToolStripMenuItem.Text = "Ctrl+Alt+P";
        hotkeyCtrlAltPToolStripMenuItem.Click += HandleSelectHotkeyPreset;

        hotkeyCtrlShiftF12ToolStripMenuItem.Name = "hotkeyCtrlShiftF12ToolStripMenuItem";
        hotkeyCtrlShiftF12ToolStripMenuItem.Size = new Size(175, 22);
        hotkeyCtrlShiftF12ToolStripMenuItem.Text = "Ctrl+Shift+F12";
        hotkeyCtrlShiftF12ToolStripMenuItem.Click += HandleSelectHotkeyPreset;

        hotkeyCtrlShiftF11ToolStripMenuItem.Name = "hotkeyCtrlShiftF11ToolStripMenuItem";
        hotkeyCtrlShiftF11ToolStripMenuItem.Size = new Size(175, 22);
        hotkeyCtrlShiftF11ToolStripMenuItem.Text = "Ctrl+Shift+F11";
        hotkeyCtrlShiftF11ToolStripMenuItem.Click += HandleSelectHotkeyPreset;

        hotkeyCtrlShiftF10ToolStripMenuItem.Name = "hotkeyCtrlShiftF10ToolStripMenuItem";
        hotkeyCtrlShiftF10ToolStripMenuItem.Size = new Size(175, 22);
        hotkeyCtrlShiftF10ToolStripMenuItem.Text = "Ctrl+Shift+F10";
        hotkeyCtrlShiftF10ToolStripMenuItem.Click += HandleSelectHotkeyPreset;

        hotkeyCtrlShiftF9ToolStripMenuItem.Name = "hotkeyCtrlShiftF9ToolStripMenuItem";
        hotkeyCtrlShiftF9ToolStripMenuItem.Size = new Size(175, 22);
        hotkeyCtrlShiftF9ToolStripMenuItem.Text = "Ctrl+Shift+F9";
        hotkeyCtrlShiftF9ToolStripMenuItem.Click += HandleSelectHotkeyPreset;

        startWithWindowsSeparatorToolStripMenuItem.Name = "startWithWindowsSeparatorToolStripMenuItem";
        startWithWindowsSeparatorToolStripMenuItem.Size = new Size(177, 6);

        helpToolStripMenuItem.Name = "helpToolStripMenuItem";
        helpToolStripMenuItem.Size = new Size(180, 22);
        helpToolStripMenuItem.Text = "Help";
        helpToolStripMenuItem.Click += HandleHelp;

        aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
        aboutToolStripMenuItem.Size = new Size(180, 22);
        aboutToolStripMenuItem.Text = "About";
        aboutToolStripMenuItem.Click += HandleAbout;

        traySeparatorToolStripMenuItem.Name = "traySeparatorToolStripMenuItem";
        traySeparatorToolStripMenuItem.Size = new Size(177, 6);

        exitToolStripMenuItem.Name = "exitToolStripMenuItem";
        exitToolStripMenuItem.Size = new Size(180, 22);
        exitToolStripMenuItem.Text = "Exit";
        exitToolStripMenuItem.Click += HandleExit;

        trayIcon.ContextMenuStrip = trayContextMenuStrip;
        trayIcon.Text = "Prevent Screen Saver";
        trayIcon.Visible = true;
        trayIcon.MouseClick += HandleTrayMouseClick;
        trayIcon.MouseDoubleClick += HandleTrayMouseDoubleClick;

        statusLabel.AutoSize = true;
        statusLabel.Location = new Point(29, 35);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(41, 15);
        statusLabel.TabIndex = 0;
        statusLabel.Text = "State:";

        statusValueLabel.AutoSize = true;
        statusValueLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
        statusValueLabel.Location = new Point(76, 30);
        statusValueLabel.Name = "statusValueLabel";
        statusValueLabel.Size = new Size(42, 21);
        statusValueLabel.TabIndex = 1;
        statusValueLabel.Text = "Idle";

        mainActionButton.Location = new Point(29, 76);
        mainActionButton.Name = "mainActionButton";
        mainActionButton.Size = new Size(180, 32);
        mainActionButton.TabIndex = 2;
        mainActionButton.Text = "Activate";
        mainActionButton.UseVisualStyleBackColor = true;
        mainActionButton.Click += HandleMainButtonClick;

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(248, 141);
        Controls.Add(mainActionButton);
        Controls.Add(statusValueLabel);
        Controls.Add(statusLabel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = true;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Prevent Screen Saver";
        Resize += (_, _) =>
        {
            if (WindowState == FormWindowState.Minimized)
            {
                HideToTray();
            }
        };
        trayContextMenuStrip.ResumeLayout(false);
    }

    #endregion
}
