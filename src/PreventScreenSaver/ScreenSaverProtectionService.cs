using System.Runtime.InteropServices;

namespace PreventScreenSaver;

internal sealed class ScreenSaverProtectionService
{
    private const uint EsContinuous = 0x80000000;
    private const uint EsDisplayRequired = 0x00000002;

    private bool protectionActive;

    public bool IsProtectionActive => protectionActive;

    public bool StartProtection()
    {
        uint result = SetThreadExecutionState(EsContinuous | EsDisplayRequired);

        if (result == 0)
        {
            return false;
        }

        protectionActive = true;
        return true;
    }

    public void StopProtection()
    {
        if (!protectionActive)
        {
            return;
        }

        SetThreadExecutionState(EsContinuous);
        protectionActive = false;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern uint SetThreadExecutionState(uint esFlags);
}