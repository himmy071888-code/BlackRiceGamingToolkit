using System.Diagnostics;
using System.Windows;
using BlackRiceGamingToolkit.Services;

namespace BlackRiceGamingToolkit;

public partial class MainWindow : Window
{
    private readonly SystemInfoService _systemInfo = new();
    private readonly CleanerService _cleaner = new();
    private IReadOnlyList<string> _scannedFiles = Array.Empty<string>();

    public MainWindow()
    {
        InitializeComponent();
        Loaded += async (_, _) => await LoadSystemInfoAsync();
    }

    private async Task LoadSystemInfoAsync()
    {
        try
        {
            var info = await _systemInfo.GetAsync();
            CpuText.Text = info.Cpu;
            GpuText.Text = info.Gpu;
            RamText.Text = $"{info.RamGb:0.0} GB";
            DriveText.Text = $"{info.SystemDriveFreeGb:0.0} GB free";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"System information error: {ex.Message}";
        }
    }

    private void ShowPanel(UIElement panel, string title, string subtitle)
    {
        DashboardPanel.Visibility = Visibility.Collapsed;
        CleanerPanel.Visibility = Visibility.Collapsed;
        BoosterPanel.Visibility = Visibility.Collapsed;
        RepairPanel.Visibility = Visibility.Collapsed;
        panel.Visibility = Visibility.Visible;
        PageTitle.Text = title;
        PageSubtitle.Text = subtitle;
    }

    private void Dashboard_Click(object sender, RoutedEventArgs e) =>
        ShowPanel(DashboardPanel, "Dashboard", "Your gaming PC overview");

    private void Cleaner_Click(object sender, RoutedEventArgs e) =>
        ShowPanel(CleanerPanel, "Deep Cleaner", "Review safe temporary files before deletion");

    private void Booster_Click(object sender, RoutedEventArgs e) =>
        ShowPanel(BoosterPanel, "Game Booster", "Reversible Windows gaming optimizations");

    private void Repair_Click(object sender, RoutedEventArgs e) =>
        ShowPanel(RepairPanel, "Windows Repair", "Official Windows diagnostic and repair tools");

    private async void AnalyzeCleaner_Click(object sender, RoutedEventArgs e)
    {
        ShowPanel(CleanerPanel, "Deep Cleaner", "Review safe temporary files before deletion");
        StatusText.Text = "Scanning...";
        var result = await _cleaner.ScanAsync();
        _scannedFiles = result.Files;
        CleanerResult.Text = $"Found {result.Files.Count:N0} files using approximately {result.TotalBytes / 1024d / 1024d:0.0} MB.";
        CleanButton.IsEnabled = result.Files.Count > 0;
        StatusText.Text = "Scan complete.";
    }

    private async void Clean_Click(object sender, RoutedEventArgs e)
    {
        if (_scannedFiles.Count == 0) return;
        var confirm = MessageBox.Show(
            $"Delete {_scannedFiles.Count:N0} scanned temporary files?",
            "Confirm cleanup",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (confirm != MessageBoxResult.Yes) return;
        var deleted = await _cleaner.DeleteAsync(_scannedFiles);
        CleanerResult.Text = $"Deleted {deleted:N0} files. Locked files were skipped.";
        StatusText.Text = "Cleanup complete.";
        CleanButton.IsEnabled = false;
    }

    private void EnableGameMode_Click(object sender, RoutedEventArgs e)
    {
        OptimizationService.EnableGameMode();
        StatusText.Text = "Windows Game Mode enabled.";
    }

    private void PowerPlan_Click(object sender, RoutedEventArgs e)
    {
        OptimizationService.SetHighPerformancePowerPlan();
        StatusText.Text = "High Performance power plan requested.";
    }

    private void FlushDns_Click(object sender, RoutedEventArgs e)
    {
        OptimizationService.RunElevated("ipconfig", "/flushdns");
        StatusText.Text = "DNS flush launched.";
    }

    private void Sfc_Click(object sender, RoutedEventArgs e)
    {
        OptimizationService.RunElevated("cmd.exe", "/k sfc /scannow");
        StatusText.Text = "SFC launched as administrator.";
    }

    private void Dism_Click(object sender, RoutedEventArgs e)
    {
        OptimizationService.RunElevated("cmd.exe", "/k DISM /Online /Cleanup-Image /RestoreHealth");
        StatusText.Text = "DISM launched as administrator.";
    }
}
