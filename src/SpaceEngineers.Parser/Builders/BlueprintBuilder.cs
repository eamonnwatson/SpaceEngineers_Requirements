using FluentResults;
using SpaceEngineers.Application.Interfaces;
using SpaceEngineers.Parser.Errors;
using SpaceEngineers.Parser.Interfaces;
using SpaceEngineers.Parser.Models;

namespace SpaceEngineers.Parser.Builders;

internal class BlueprintBuilder(ISbcParser<Blueprint> parser, IConsoleWriter console)
    : BuilderBase<Blueprint>(parser, FILENAMEPATTERN, console)
{
    private const string FILENAMEPATTERN = "Blueprints*.sbc";
    public override Error GeneralError { get; } = ParserError.GeneralBlueprintError;
    protected override Error ResultEmpty { get; } = ParserError.NoBlueprints;
    public override void AssignData(SBCData data, IList<Blueprint> values)
    {
        data.Blueprints = values
            .Where(bp => !bp.SubtypeId.Contains("scrap", StringComparison.InvariantCultureIgnoreCase))  // removed to avoid blueprint problems as scrap can be converted into iron
            .ToList();
    }
}