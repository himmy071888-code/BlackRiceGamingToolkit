namespace BlackRiceGamingToolkit.Models;

public sealed class LargeFileItem
{
    public string FullPath { get; init; } = "";
    public long SizeBytes { get; init; }
    public DateTime LastModified { get; init; }
    public string SizeText => FileSizeFormatter.Format(SizeBytes);
}

public static class FileSizeFormatter
{
    public static string Format(long bytes)
    {
        string[] units = ["B", "KB", "MB", "GB", "TB"];
        double value = bytes;
        int index = 0;
        while (value >= 1024 && index < units.Length - 1)
        {
            value /= 1024;
            index++;
        }
        return $"{value:0.##} {units[index]}";
    }
}
