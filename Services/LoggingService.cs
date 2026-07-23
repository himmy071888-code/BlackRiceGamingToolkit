namespace BlackRiceGamingToolkit.Services;

public static class LoggingService
{
    private static readonly string DirectoryPath =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            "BlackRiceGamingToolkit");

    public static readonly string LogPath = Path.Combine(DirectoryPath, "toolkit.log");

    public static void Write(string message)
    {
        try
        {
            Directory.CreateDirectory(DirectoryPath);
            File.AppendAllText(LogPath, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}  {message}{Environment.NewLine}");
        }
        catch
        {
            // Logging must never crash the application.
        }
    }
}
