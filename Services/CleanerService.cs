namespace BlackRiceGamingToolkit.Services;

public sealed record CleanerScanResult(IReadOnlyList<string> Files, long TotalBytes);

public sealed class CleanerService
{
    private static readonly string[] SafeFolders =
    {
        Path.GetTempPath(),
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "D3DSCache")
    };

    public Task<CleanerScanResult> ScanAsync() => Task.Run(() =>
    {
        var files = new List<string>();
        long total = 0;

        foreach (var folder in SafeFolders.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (!Directory.Exists(folder)) continue;
            try
            {
                foreach (var file in Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories))
                {
                    try
                    {
                        var info = new FileInfo(file);
                        files.Add(file);
                        total += info.Length;
                    }
                    catch { }
                }
            }
            catch { }
        }

        return new CleanerScanResult(files, total);
    });

    public Task<int> DeleteAsync(IReadOnlyList<string> files) => Task.Run(() =>
    {
        int deleted = 0;
        foreach (var file in files)
        {
            try
            {
                File.Delete(file);
                deleted++;
            }
            catch { }
        }
        return deleted;
    });
}
