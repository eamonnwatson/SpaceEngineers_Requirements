using MediatR;
using SpaceEngineers.Application.Commands;
using SpaceEngineers.Application.Commands.Blueprint;
using SpaceEngineers.Application.Commands.CubeBlock;
using SpaceEngineers.Application.Commands.PhysicalItem;
using SpaceEngineers.Application.Interfaces;
using SpaceEngineers.Parser.Interfaces;
using SpaceEngineersRequirements.Parameters;
using Spectre.Console.Cli;

namespace SpaceEngineersRequirements.Commands;

internal class BuildDatabaseCommand(ISbcDataUtility dataUtility,
                            IConsoleWriter console,
                            ISbcMapper mapper,
                            ISpaceEngineersLocator locator,
                            ISender sender,
                            IUnitOfWork unitOfWork) : AsyncCommand<BuildDatabaseSettings>
{
    private const string SPACE_ENGINEERS_CONTENT_FOLDER = "content\\data";

    public override async Task<int> ExecuteAsync(CommandContext context, BuildDatabaseSettings settings, CancellationToken cancellationToken)
    {
        if (settings.Path is null)
        {
            console.Output("Finding Space Engineers...");
            var path = locator.GetLocation();
            if (path.IsFailed)
            {
                console.Error(path.Errors);
                return -1;
            }
            console.Output("Space Engineers Found : {0}", path.Value);
            settings.Path = path.Value;
        }

        console.Output("Build Database...");
        var result = await dataUtility.GetRawDataAsync(Path.Combine(settings.Path, SPACE_ENGINEERS_CONTENT_FOLDER), cancellationToken);

        if (result.IsFailed)
        {
            console.Error(result.Errors);
            return -1;
        }

        console.Output("Mapping Objects...");
        var ammo = mapper.MapAmmoMagazines(result.Value.AmmoMagazines);
        var comp = mapper.MapComponents(result.Value.Components);
        var pi = mapper.MapPhysicalItems(result.Value.PhysicalItems);

        pi = ammo.Concat(comp).Concat(pi).ToList();

        var bp = mapper.MapBlueprints(result.Value.Blueprints, pi);
        var blocks = mapper.MapCubeBlocks(result.Value, pi, bp);

        await sender.Send(new ResetDatabaseCommand(), cancellationToken);

        var save = await unitOfWork.ExecuteInTransactionAsync(async token =>
        {
            var r = await sender.Send(new SavePhysicalItemsRequest(pi), token);
            if (r.IsFailed)
                return r;

            r = await sender.Send(new SaveBlueprintRequest(bp), token);
            if (r.IsFailed)
                return r;

            return await sender.Send(new SaveCubeBlocksRequest(blocks), token);
        }, cancellationToken);

        if (save.IsFailed)
        {
            console.Error(save.Errors);
            return -1;
        }

        console.Success("Database Update Completed");
        return 0;
    }
}