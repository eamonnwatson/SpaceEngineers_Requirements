using MediatR;
using SpaceEngineers.Application.Interfaces;
using SpaceEngineers.Application.Queries.CubeBlock;
using SpaceEngineers.Data.Collections;
using SpaceEngineers.Data.Entities;
using SpaceEngineers.Parser.Interfaces;
using SpaceEngineers.Parser.Models;
using SpaceEngineersRequirements.Parameters;
using Spectre.Console.Cli;

namespace SpaceEngineersRequirements.Commands;

internal class ParseBlueprintCommand(ISbcParser<CubeGrid> parser,
                                     IConsoleWriter console,
                                     ISbcMapper mapper,
                                     ISender sender,
                                     IReportWriter reportWriter) : AsyncCommand<ParseBlueprintSettings>
{
    public override async Task<int> ExecuteAsync(CommandContext context, ParseBlueprintSettings settings, CancellationToken cancellationToken)
    {
        var cubeGrids = (await GetCubeGrids(settings.Path, cancellationToken)).ToList();
        if (cubeGrids.Count == 0)
            return -1;

        var cubeBlocks = await GetCubeBlockCollection(cancellationToken);
        if (cubeBlocks == null)
            return -1;

        var blueprintCubeBlocks = mapper.MapBlueprintCubeBlocks(cubeGrids).ToList();
        var blueprintCubeBlockResult = cubeBlocks.FindBlueprintCubeBlocks(blueprintCubeBlocks);
        var shipBluePrint = ShipBlueprint.Create(cubeGrids[0].DisplayName, cubeBlocks, blueprintCubeBlocks, blueprintCubeBlockResult);

        if (shipBluePrint.IsFailed)
        {
            console.Error(shipBluePrint.Errors);
            return -1;
        }

        var report = reportWriter.CreateReport(shipBluePrint.Value);

        if (settings.OutputToConsole)
        {
            console.Output("");
            console.Output(report);
            return 0;
        }

        var outputFilename = string.IsNullOrWhiteSpace(settings.FileName)
            ? GetValidFileName(shipBluePrint.Value.GridName)
            : settings.FileName;

        await File.WriteAllTextAsync(outputFilename, report, cancellationToken);

        return 0;
    }

    internal static string GetValidFileName(string gridName)
    {
        if (string.IsNullOrWhiteSpace(gridName))
            gridName = "Unnamed";

        var invalid = Path.GetInvalidFileNameChars();
        var cleaned = string.Concat(gridName.Trim().Select(c => invalid.Contains(c) ? '_' : c));
        return string.Concat("BP_", cleaned, ".txt");
    }

    private async Task<IEnumerable<CubeGrid>> GetCubeGrids(string path, CancellationToken cancellationToken)
    {
        console.Output("Parsing {0}", path);
        var items = await parser.ParseAsync(path, cancellationToken);

        if (items.IsFailed)
        {
            console.Error(items.Errors);
            return Enumerable.Empty<CubeGrid>();
        }

        if (!items.Value.Any())
        {
            console.Warning("No Cubegrids found...");
            return Enumerable.Empty<CubeGrid>();
        }

        return items.Value;
    }

    private async Task<CubeBlockCollection?> GetCubeBlockCollection(CancellationToken cancellationToken)
    {
        var cbs = await sender.Send(new GetCubeBlocksQuery(), cancellationToken);

        if (cbs.IsFailed)
        {
            console.Error(cbs.Errors);
            return null;
        }

        return cbs.Value;
    }
}