using FluentResults;
using Microsoft.Extensions.Logging.Abstractions;
using SpaceEngineers.Parser;
using SpaceEngineers.Parser.Interfaces;
using SpaceEngineers.Parser.Models;

namespace SpaceEngineers.Tests;

public class SbcDataUtilityTests
{
    private sealed class FakeBuilder : IDataBuilder
    {
        public Error GeneralError { get; } = new("fake");

        public Task<Result> BuildDataAsync(SBCData data, string spaceEngineersPath, CancellationToken token)
        {
            data.Components = [new Component { DisplayName = "DisplayName_Item_SteelPlate" }, new Component { DisplayName = "Unlocalized" }];
            data.Localizations = [new Localization { Name = "DisplayName_Item_SteelPlate", Value = "Steel Plate" }];
            return Task.FromResult(Result.Ok());
        }
    }

    [Fact]
    public async Task GetRawDataAsync_LocalizesDisplayNamesAndKeepsUnmatched()
    {
        var utility = new SbcDataUtility([new FakeBuilder()], NullLogger<SbcDataUtility>.Instance);

        var result = await utility.GetRawDataAsync("path", CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("Steel Plate", result.Value.Components[0].DisplayName);
        Assert.Equal("Unlocalized", result.Value.Components[1].DisplayName);
    }
}
