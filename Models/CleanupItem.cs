namespace BlackRiceGamingToolkit.Models;

public sealed class CleanupItem
{
    public string Name { get; init; } = "";
    public string Path { get; init; } = "";
    public bool IsSelected { get; set; } = true;
    public long EstimatedBytes { get; set; }
    public string Category { get; init; } = "";
}
