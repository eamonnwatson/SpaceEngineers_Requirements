using SpaceEngineers.Data.Entities;

namespace SpaceEngineers.Application.Reports;

[Flags]
public enum ReportSections
{
    None = 0,
    Components = 1,
    Assemblers = 2,
    Ingots = 4,
    Refineries = 8,
    Ores = 16,
    All = Components | Assemblers | Ingots | Refineries | Ores
}

public sealed record ReportOptions(ReportSections Sections, ProductionCubeBlock? Refinery = null)
{
    public static ReportOptions All { get; } = new(ReportSections.All);

    public bool Includes(ReportSections section) => (Sections & section) == section;
}
