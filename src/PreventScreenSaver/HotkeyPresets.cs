namespace PreventScreenSaver;

internal sealed record HotkeyPreset(string Id, string DisplayName, HotkeyModifiers Modifiers, Keys Key);

internal static class HotkeyPresets
{
    public const string CtrlAltPId = "ctrl-alt-p";
    public const string CtrlShiftF12Id = "ctrl-shift-f12";
    public const string CtrlShiftF11Id = "ctrl-shift-f11";
    public const string CtrlShiftF10Id = "ctrl-shift-f10";
    public const string CtrlShiftF9Id = "ctrl-shift-f9";

    private static readonly HotkeyPreset[] Presets =
    {
        new(CtrlAltPId, "Ctrl+Alt+P", HotkeyModifiers.Control | HotkeyModifiers.Alt, Keys.P),
        new(CtrlShiftF12Id, "Ctrl+Shift+F12", HotkeyModifiers.Control | HotkeyModifiers.Shift, Keys.F12),
        new(CtrlShiftF11Id, "Ctrl+Shift+F11", HotkeyModifiers.Control | HotkeyModifiers.Shift, Keys.F11),
        new(CtrlShiftF10Id, "Ctrl+Shift+F10", HotkeyModifiers.Control | HotkeyModifiers.Shift, Keys.F10),
        new(CtrlShiftF9Id, "Ctrl+Shift+F9", HotkeyModifiers.Control | HotkeyModifiers.Shift, Keys.F9)
    };

    public static HotkeyPreset Default => Presets[0];

    public static IReadOnlyList<HotkeyPreset> All => Presets;

    public static HotkeyPreset Resolve(string? id)
    {
        if (!string.IsNullOrWhiteSpace(id))
        {
            foreach (HotkeyPreset preset in Presets)
            {
                if (string.Equals(preset.Id, id, StringComparison.OrdinalIgnoreCase))
                {
                    return preset;
                }
            }
        }

        return Default;
    }
}