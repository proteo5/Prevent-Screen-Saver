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
    private ToolStripMenuItem startWithWindowsToolStripMenuItem = null!;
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
        if (disposing && (components != null))
        {
            idleIcon.Dispose();
            activeIcon.Dispose();
            components.Dispose();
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
        startWithWindowsToolStripMenuItem = new ToolStripMenuItem();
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

        trayContextMenuStrip.Items.AddRange(new ToolStripItem[] { activateToolStripMenuItem, deactivateToolStripMenuItem, startWithWindowsSeparatorToolStripMenuItem, startWithWindowsToolStripMenuItem, helpToolStripMenuItem, aboutToolStripMenuItem, traySeparatorToolStripMenuItem, exitToolStripMenuItem });
        trayContextMenuStrip.Name = "trayContextMenuStrip";
        trayContextMenuStrip.Size = new Size(181, 148);

        activateToolStripMenuItem.Name = "activateToolStripMenuItem";
        activateToolStripMenuItem.Size = new Size(152, 22);
        activateToolStripMenuItem.Text = "Activate";
        activateToolStripMenuItem.Click += HandleActivate;

        deactivateToolStripMenuItem.Name = "deactivateToolStripMenuItem";
        deactivateToolStripMenuItem.Size = new Size(152, 22);
        deactivateToolStripMenuItem.Text = "Deactivate";
        deactivateToolStripMenuItem.Click += HandleDeactivate;

        startWithWindowsToolStripMenuItem.Name = "startWithWindowsToolStripMenuItem";
        startWithWindowsToolStripMenuItem.Size = new Size(180, 22);
        startWithWindowsToolStripMenuItem.Text = "Start with Windows";
        startWithWindowsToolStripMenuItem.Click += HandleToggleStartWithWindows;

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
        trayIcon.DoubleClick += HandleTrayDoubleClick;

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
