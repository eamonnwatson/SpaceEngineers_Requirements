using SpaceEngineers.Application.Reports;
using SpaceEngineers.Data.Entities;

namespace SpaceEngineers.Application.Interfaces;

public interface IReportWriter
{
    string CreateReport(ShipBlueprint shipBlueprint);
    string CreateReport(ShipBlueprint shipBlueprint, ReportOptions options);
}