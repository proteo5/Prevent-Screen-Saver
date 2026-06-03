namespace PreventScreenSaver;

internal sealed class HelpForm : Form
{
    public HelpForm()
    {
        InitializeLayout();
    }

    private void InitializeLayout()
    {
        SuspendLayout();

        Text = "Help - Prevent Screen Saver";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(620, 430);

        Label titleLabel = new()
        {
            Text = "How To Use Prevent Screen Saver",
            Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point),
            Location = new Point(24, 18),
            AutoSize = true
        };

        TextBox manualTextBox = new()
        {
            Location = new Point(24, 52),
            Size = new Size(572, 326),
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            BorderStyle = BorderStyle.FixedSingle,
            Text =
                "1. Start the app. It will stay in the system tray.\r\n\r\n" +
                "2. Left-click the tray icon to quickly toggle protection Active or Idle.\r\n\r\n" +
                "3. Double-click the tray icon also toggles protection state.\r\n\r\n" +
                "4. Right-click the tray icon for full controls: Activate, Deactivate, Open, Start with Windows, Hotkey, Help, About, Exit.\r\n\r\n" +
                "5. In Hotkey, keep Enabled checked and choose one of the available shortcuts to toggle protection from the keyboard.\r\n\r\n" +
                "6. Optional: enable Start with Windows from the tray menu to launch the app automatically at sign-in.\r\n\r\n" +
                "7. Use About to see project details and repository link.\r\n\r\n" +
                "8. Use Exit from the tray menu to close the app cleanly.\r\n\r\n" +
                "Notes:\r\n" +
                "- Only one app instance is allowed at a time.\r\n" +
                "- If activation fails, the app stays in idle mode and shows an error message.\r\n" +
                "- If a hotkey is unavailable, select a different preset from the Hotkey menu."
        };

        Button closeButton = new()
        {
            Text = "Close",
            Location = new Point(518, 390),
            Size = new Size(78, 28),
            DialogResult = DialogResult.OK
        };

        Controls.Add(titleLabel);
        Controls.Add(manualTextBox);
        Controls.Add(closeButton);
        AcceptButton = closeButton;

        ResumeLayout(false);
        PerformLayout();
    }
}