namespace PreventScreenSaver;

internal sealed class DiagnosticsLog
{
    public static string LogDirectory => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "PreventScreenSaver");

    public static string LogPath => Path.Combine(LogDirectory, "log.txt");

    public void Write(string message)
    {
        Directory.CreateDirectory(LogDirectory);
        string line = $"{DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss zzz} {message}{Environment.NewLine}";
        File.AppendAllText(LogPath, line);
    }
}