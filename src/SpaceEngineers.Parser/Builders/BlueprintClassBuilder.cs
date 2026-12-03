using FluentResults;
using SpaceEngineers.Application.Interfaces;
using SpaceEngineers.Parser.Errors;
using SpaceEngineers.Parser.Interfaces;
using SpaceEngineers.Parser.Models;

namespace SpaceEngineers.Parser.Builders;

internal class BlueprintClassBuilder(ISbcParser<BlueprintClass> parser, IConsoleWriter console)
    : BuilderBase<BlueprintClass>(parser, FILENAMEPATTERN, console)
{
    private const string FILENAMEPATTERN = "BlueprintClasses*.sbc";
    public override Error GeneralError { get; } = ParserError.GeneralBlueprintClassError;
    protected override Error ResultEmpty { get; } = ParserError.NoBlueprintClasses;

    public override void AssignData(SBCData data, IList<BlueprintClass> values)
    {
        data.BlueprintClasss = values.ToList();
    }

}