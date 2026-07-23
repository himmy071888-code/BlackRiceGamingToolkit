using BlackRiceGamingToolkit.Models;

namespace BlackRiceGamingToolkit.Services;

public sealed class LargeFileScannerService
{
    private static readonly string[] ProtectedRoots =
    [
        Environment.GetFolderPath(Environment.SpecialFolder.Windows),
        Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
        Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86)
    ];

    public async Task<IReadOnlyList<LargeFileItem>> ScanAsync(
        string root,
        long minimumBytes,
        IProgress<string>? progress = null,
        CancellationToken cancellationToken = default)
    {
        return await Task.Run(() =>
        {
            var results = new List<LargeFileItem>();
            var pending = new Stack<string>();
            pending.Push(root);
            int folders = 0;

            while (pending.Count > 0)
            {
                cancellationToken.ThrowIfCancellationRequested();
                string current = pending.Pop();
                folders++;
                if (folders % 25 == 0) progress?.Report($"Scanning: {current}");

                try
                {
                    foreach (string file in Directory.EnumerateFiles(current))
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        try
                        {
                            FileInfo info = new(file);
                            if (info.Length >= minimumBytes)
                            {
                                results.Add(new LargeFileItem
                                {
                                    FullPath = info.FullName,
                                    SizeBytes = info.Length,
                                    LastModified = info.LastWriteTime
                                });
                            }
                        }
                        catch
                        {
                        }
                    }

                    foreach (string directory in Directory.EnumerateDirectories(current))
                    {
                        try
                        {
                            var attributes = File.GetAttributes(directory);
                            if ((attributes & FileAttributes.ReparsePoint) == 0)
                                pending.Push(directory);
                        }
                        catch
                        {
                        }
                    }
                }
                catch
                {
                }
            }

            return (IReadOnlyList<LargeFileItem>)results
                .OrderByDescending(x => x.SizeBytes)
                .Take(500)
                .ToList();
        }, cancellationToken);
    }

    public bool IsProtectedPath(string path)
    {
        string full = Path.GetFullPath(path);
        return ProtectedRoots.Any(root =>
            !string.IsNullOrWhiteSpace(root) &&
            full.StartsWith(Path.GetFullPath(root), StringComparison.OrdinalIgnoreCase));
    }
}
