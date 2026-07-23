using System.Management;
using BlackRiceGamingToolkit.Models;

namespace BlackRiceGamingToolkit.Services;

public sealed class SystemInfoService
{
    public Task<SystemSnapshot> GetAsync() => Task.Run(() =>
    {
        string cpu = QueryFirst("Win32_Processor", "Name") ?? "Unknown CPU";
        string gpu = QueryFirst("Win32_VideoController", "Name") ?? "Unknown GPU";

        var ramBytes = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes;
        if (ramBytes <= 0)
        {
            using var searcher = new ManagementObjectSearcher("SELECT TotalPhysicalMemory FROM Win32_ComputerSystem");
            var item = searcher.Get().Cast<ManagementObject>().FirstOrDefault();
            ramBytes = item?["TotalPhysicalMemory"] is ulong u ? (long)u : 0;
        }

        var drive = new DriveInfo(Path.GetPathRoot(Environment.SystemDirectory)!);
        return new SystemSnapshot(
            cpu.Trim(),
            gpu.Trim(),
            ramBytes / 1024d / 1024d / 1024d,
            drive.AvailableFreeSpace / 1024d / 1024d / 1024d);
    });

    private static string? QueryFirst(string className, string property)
    {
        using var searcher = new ManagementObjectSearcher($"SELECT {property} FROM {className}");
        foreach (ManagementObject item in searcher.Get())
            return item[property]?.ToString();
        return null;
    }
}
