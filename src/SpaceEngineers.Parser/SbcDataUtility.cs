using FluentResults;
using Microsoft.Extensions.Logging;
using SpaceEngineers.Parser.Interfaces;
using SpaceEngineers.Parser.Models;

namespace SpaceEngineers.Parser;

internal class SbcDataUtility(IEnumerable<IDataBuilder> dataBuilders, ILogger<SbcDataUtility> logger) : ISbcDataUtility
{
    public async Task<Result<SBCData>> GetRawDataAsync(string spaceEngineersPath, CancellationToken token = default)
    {
        var sbcData = new SBCData();

        foreach (var dataBuilder in dataBuilders)
        {
            logger.LogDebug("Starting Databuilder : {databuilderName}", dataBuilder.GetType().Name);
            var result = await dataBuilder.BuildDataAsync(sbcData, spaceEngineersPath, token);

            if (result.IsFailed)
                return Result.Fail(dataBuilder.GeneralError).WithErrors(result.Errors);
        }

        UpdateDisplayNames(sbcData);

        return sbcData;
    }

    private static void UpdateDisplayNames(SBCData data)
    {
        var localizations = new Dictionary<string, string>();
        foreach (var l in data.Localizations)
            localizations.TryAdd(l.Name, l.Value);

        UpdateItems(data.AmmoMagazines, localizations);
        UpdateItems(data.BlockCategories, localizations);
        UpdateItems(data.Components, localizations);
        UpdateItems(data.CubeBlocks, localizations);
        UpdateItems(data.Blueprints, localizations);
        UpdateItems(data.BlueprintClasss, localizations);
        UpdateItems(data.PhysicalItems, localizations);
    }
    private static void UpdateItems(IReadOnlyList<IModel> models, Dictionary<string, string> localizations)
    {
        foreach (var model in models)
        {
            if (localizations.TryGetValue(model.DisplayName, out var value))
                model.DisplayName = value;
        }
    }

}