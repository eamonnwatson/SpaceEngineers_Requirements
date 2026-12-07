using SpaceEngineers.Application.Reports;
using SpaceEngineers.Data.Entities;

namespace SpaceEngineers.Application.Interfaces;

/// <summary>Formats a <see cref="ShipBlueprint"/> calculation as a text report.</summary>
public interface IReportWriter
{
    /// <summary>Creates a plain-text report containing all sections.</summary>
    string CreateReport(ShipBlueprint shipBlueprint);
    /// <summary>Creates a plain-text report limited to the sections in <paramref name="options"/>.</summary>
    string CreateReport(ShipBlueprint shipBlueprint, ReportOptions options);
}