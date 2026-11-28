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
    private readonly ISbcParser<CubeGrid> parser = parser;
    private readonly IConsoleWriter console = console;
    private readonly ISbcMapper mapper = mapper;
    private readonly ISender sender = sender;
    private readonly IReportWriter reportWriter = reportWriter;

    public override async Task<int> ExecuteAsync(CommandContext context, ParseBlueprintSettings settings, CancellationToken cancellationToken)
    {
        var cubeBlocks = await GetCubeBlockCollection(cancellationToken);
        var cubeGrids = await GetCubeGrids(settings.Path, cancellationToken);
        if (cubeBlocks == null || !cubeGrids.Any())
            return -1;

        var blueprintCubeBlocks = mapper.MapBlueprintCubeBlocks(cubeGrids);
        var blueprintCubeBlockResult = cubeBlocks.FindBlueprintCubeBlocks(blueprintCubeBlocks);
        var shipBluePrint = new ShipBlueprint(cubeGrids.First().DisplayName, cubeBlocks, blueprintCubeBlocks, blueprintCubeBlockResult);

        var report = reportWriter.CreateReport(shipBluePrint);

        if (settings.OutputToConsole)
        {
            console.Output("");
            console.Output(report);
            return 0;
        }

        var outputFilename = GetValidFileName(shipBluePrint.GridName);

        if (!string.IsNullOrWhiteSpace(settings.FileName))
            outputFilename = settings.FileName;

        await File.WriteAllTextAsync(outputFilename, report, cancellationToken);

        return 0;
    }

    private static string GetValidFileName(string gridName)
    {
        foreach (var c in Path.GetInvalidFileNameChars())
        {
            gridName = gridName.Replace(c, char.MinValue);
        }
        return string.Concat("BP_", gridName, ".txt");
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