using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace PreventScreenSaver;

internal static class TrayIconFactory
{
    public static Icon CreateIdleIcon()
    {
        return CreateIcon(Color.FromArgb(97, 110, 128), drawCheckmark: false);
    }

    public static Icon CreateActiveIcon()
    {
        return CreateIcon(Color.FromArgb(32, 158, 97), drawCheckmark: true);
    }

    private static Icon CreateIcon(Color accentColor, bool drawCheckmark)
    {
        using Bitmap bitmap = new(16, 16);
        using Graphics graphics = Graphics.FromImage(bitmap);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.Clear(Color.Transparent);

        using SolidBrush borderBrush = new(Color.FromArgb(36, 45, 60));
        using SolidBrush fillBrush = new(accentColor);
        graphics.FillEllipse(borderBrush, 0, 0, 15, 15);
        graphics.FillEllipse(fillBrush, 1, 1, 13, 13);

        if (drawCheckmark)
        {
            using Pen checkPen = new(Color.White, 2f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };
            graphics.DrawLines(checkPen, new[]
            {
                new Point(4, 8),
                new Point(7, 11),
                new Point(12, 5)
            });
        }
        else
        {
            using Pen pausePen = new(Color.White, 2f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };
            graphics.DrawLine(pausePen, 6, 4, 6, 11);
            graphics.DrawLine(pausePen, 10, 4, 10, 11);
        }

        IntPtr iconHandle = bitmap.GetHicon();

        try
        {
            using Icon tempIcon = Icon.FromHandle(iconHandle);
            return (Icon)tempIcon.Clone();
        }
        finally
        {
            _ = DestroyIcon(iconHandle);
        }
    }

    [DllImport("user32.dll")]
    private static extern bool DestroyIcon(IntPtr hIcon);
}