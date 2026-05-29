using System.Diagnostics;

namespace PreventScreenSaver;

internal sealed class AboutForm : Form
{
    private const string RepositoryUrl = "https://github.com/proteo5/Prevent-Screen-Saver";

    public AboutForm()
    {
        InitializeLayout();
    }

    private void InitializeLayout()
    {
        SuspendLayout();

        Text = "About Prevent Screen Saver";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(560, 360);

        Label descriptionLabel = new()
        {
            Text = "A lightweight utility that prevents the Windows screen saver from starting while protection mode is active.",
            Location = new Point(28, 34),
            Size = new Size(500, 44)
        };

        Label developerTitle = new()
        {
            Text = "Developer:",
            Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point),
            Location = new Point(28, 100),
            AutoSize = true
        };

        Label developerValue = new()
        {
            Text = "Alfredo Pinto Molina (aka Proteo5)",
            Location = new Point(28, 124),
            AutoSize = true
        };

        Label builtWithTitle = new()
        {
            Text = "Built with:",
            Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point),
            Location = new Point(28, 164),
            AutoSize = true
        };

        Label builtWithValue = new()
        {
            Text = "- C#\r\n- .NET 10\r\n- Windows Forms",
            Location = new Point(40, 188),
            Size = new Size(220, 56)
        };

        Label githubTitle = new()
        {
            Text = "GitHub:",
            Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point),
            Location = new Point(28, 268),
            AutoSize = true
        };

        LinkLabel repositoryLink = new()
        {
            Text = RepositoryUrl,
            Location = new Point(28, 292),
            AutoSize = true
        };
        repositoryLink.LinkClicked += (_, _) => OpenRepository();

        Button closeButton = new()
        {
            Text = "Close",
            Location = new Point(450, 318),
            Size = new Size(78, 28),
            DialogResult = DialogResult.OK
        };

        Controls.Add(descriptionLabel);
        Controls.Add(developerTitle);
        Controls.Add(developerValue);
        Controls.Add(builtWithTitle);
        Controls.Add(builtWithValue);
        Controls.Add(githubTitle);
        Controls.Add(repositoryLink);
        Controls.Add(closeButton);
        AcceptButton = closeButton;

        ResumeLayout(false);
        PerformLayout();
    }

    private static void OpenRepository()
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = RepositoryUrl,
            UseShellExecute = true
        });
    }
}