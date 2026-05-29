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
                "2. Right-click the tray icon and select Activate to prevent the screen saver from starting.\r\n\r\n" +
                "3. When protection is active, the tray icon changes to the active icon and Deactivate becomes available.\r\n\r\n" +
                "4. Select Deactivate to return Windows to normal idle behavior.\r\n\r\n" +
                "5. Optional: enable Start with Windows from the tray menu to launch the app automatically at sign-in.\r\n\r\n" +
                "6. Use About to see project details and repository link.\r\n\r\n" +
                "7. Use Exit from the tray menu to close the app cleanly.\r\n\r\n" +
                "Notes:\r\n" +
                "- Only one app instance is allowed at a time.\r\n" +
                "- If activation fails, the app stays in idle mode and shows an error message."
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