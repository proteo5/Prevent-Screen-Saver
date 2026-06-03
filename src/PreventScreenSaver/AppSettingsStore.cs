using System.Text.Json;

namespace PreventScreenSaver;

internal sealed class AppSettingsStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true
    };

    public bool StartMinimized { get; set; } = true;

    public bool LastProtectionActive { get; set; }

    public bool HotkeyEnabled { get; set; } = true;

    public string HotkeyPresetId { get; set; } = HotkeyPresets.CtrlAltPId;

    public static string SettingsDirectory => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "PreventScreenSaver");

    public static string SettingsPath => Path.Combine(SettingsDirectory, "settings.json");

    public static AppSettingsStore Load()
    {
        if (!File.Exists(SettingsPath))
        {
            return new AppSettingsStore();
        }

        string json = File.ReadAllText(SettingsPath);
        AppSettingsStore? settings = JsonSerializer.Deserialize<AppSettingsStore>(json, SerializerOptions);
        return settings ?? new AppSettingsStore();
    }

    public void Save()
    {
        Directory.CreateDirectory(SettingsDirectory);
        string json = JsonSerializer.Serialize(this, SerializerOptions);
        File.WriteAllText(SettingsPath, json);
    }
}