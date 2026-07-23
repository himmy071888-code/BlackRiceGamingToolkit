using Microsoft.Win32;
using System.Diagnostics;

namespace BlackRiceGamingToolkit.Services;

public static class OptimizationService
{
    public static void EnableGameMode()
    {
        using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\GameBar");
        key.SetValue("AllowAutoGameMode", 1, RegistryValueKind.DWord);
        key.SetValue("AutoGameModeEnabled", 1, RegistryValueKind.DWord);
    }

    public static void SetHighPerformancePowerPlan()
    {
        RunElevated("powercfg.exe", "/setactive SCHEME_MIN");
    }

    public static void RunElevated(string fileName, string arguments)
    {
        var start = new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = arguments,
            UseShellExecute = true,
            Verb = "runas"
        };
        Process.Start(start);
    }
}
