namespace BlackRiceGamingToolkit.Models;

public sealed record SystemSnapshot(
    string Cpu,
    string Gpu,
    double RamGb,
    double SystemDriveFreeGb
);
