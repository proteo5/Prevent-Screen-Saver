using System.Runtime.InteropServices;

namespace PreventScreenSaver;

[Flags]
internal enum HotkeyModifiers : uint
{
    None = 0,
    Alt = 0x0001,
    Control = 0x0002,
    Shift = 0x0004,
    NoRepeat = 0x4000
}

internal sealed class GlobalHotkeyService : IDisposable
{
    public const int WmHotkey = 0x0312;

    private nint registeredWindowHandle;
    private int registeredId;
    private bool isRegistered;

    public bool IsRegistered => isRegistered;

    public bool TryRegister(nint windowHandle, int id, HotkeyModifiers modifiers, Keys key, out string errorMessage)
    {
        errorMessage = string.Empty;

        if (windowHandle == nint.Zero)
        {
            errorMessage = "Window handle is unavailable.";
            return false;
        }

        Unregister();

        if (!RegisterHotKey(windowHandle, id, (uint)modifiers, (uint)key))
        {
            int win32Error = Marshal.GetLastWin32Error();
            errorMessage = $"Win32 error code {win32Error}.";
            return false;
        }

        registeredWindowHandle = windowHandle;
        registeredId = id;
        isRegistered = true;
        return true;
    }

    public void Unregister()
    {
        if (!isRegistered)
        {
            return;
        }

        _ = UnregisterHotKey(registeredWindowHandle, registeredId);
        registeredWindowHandle = nint.Zero;
        registeredId = 0;
        isRegistered = false;
    }

    public void Dispose()
    {
        Unregister();
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(nint hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnregisterHotKey(nint hWnd, int id);
}