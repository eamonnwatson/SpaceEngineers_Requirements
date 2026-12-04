using MediatR;
using SpaceEngineers.Application.Commands;
using SpaceEngineers.Application.Commands.Blueprint;
using SpaceEngineers.Application.Commands.CubeBlock;
using SpaceEngineers.Application.Commands.PhysicalItem;
using SpaceEngineers.Application.Interfaces;
using SpaceEngineers.Parser.Interfaces;
using SpaceEngineersRequirements.Parameters;
using Spectre.Console;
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
    private const string SPACE_ENGINEERS_BIN_FOLDER = "Bin64";
    private const string SPACE_ENGINEERS_EXE = "SpaceEngineers.exe";

    public override async Task<int> ExecuteAsync(CommandContext context, BuildDatabaseSettings settings, CancellationToken cancellationToken)
    {
        if (settings.Path is null)
        {
            console.Output("Finding Space Engineers...");
            var path = locator.GetLocation();
            if (path.IsFailed)
            {
                console.Error(path.Errors);
                var entered = PromptForLocation();
                if (entered is null)
                    return -1;
                settings.Path = entered;
            }
            else
            {
                console.Output("Space Engineers Found : {0}", path.Value);
                settings.Path = path.Value;
            }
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

    private static string? PromptForLocation()
    {
        if (!AnsiConsole.Profile.Capabilities.Interactive)
            return null;

        var input = AnsiConsole.Prompt(new TextPrompt<string>("Enter the Space Engineers installation folder [grey](blank to cancel)[/]:")
            .AllowEmpty()
            .Validate(p =>
            {
                if (string.IsNullOrWhiteSpace(p))
                    return ValidationResult.Success();
                return IsValidInstallation(NormalizePath(p))
                    ? ValidationResult.Success()
                    : ValidationResult.Error($"[red]'{Markup.Escape(p)}' does not contain {Markup.Escape(Path.Combine(SPACE_ENGINEERS_BIN_FOLDER, SPACE_ENGINEERS_EXE))} and {Markup.Escape(SPACE_ENGINEERS_CONTENT_FOLDER)}[/]");
            }));

        return string.IsNullOrWhiteSpace(input) ? null : NormalizePath(input);
    }

    private static string NormalizePath(string path)
    {
        path = path.Trim().Trim('"');
        // Accept the exe or Bin64 folder and walk back to the installation root.
        if (File.Exists(path))
            path = Path.GetDirectoryName(path) ?? path;
        if (string.Equals(Path.GetFileName(Path.TrimEndingDirectorySeparator(path)), SPACE_ENGINEERS_BIN_FOLDER, StringComparison.OrdinalIgnoreCase))
            path = Path.GetDirectoryName(Path.TrimEndingDirectorySeparator(path)) ?? path;
        return path;
    }

    private static bool IsValidInstallation(string path)
        => File.Exists(Path.Combine(path, SPACE_ENGINEERS_BIN_FOLDER, SPACE_ENGINEERS_EXE))
        && Directory.Exists(Path.Combine(path, SPACE_ENGINEERS_CONTENT_FOLDER));
}