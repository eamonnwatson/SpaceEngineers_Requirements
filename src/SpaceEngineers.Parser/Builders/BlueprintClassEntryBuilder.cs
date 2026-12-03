using FluentResults;
using SpaceEngineers.Application.Interfaces;
using SpaceEngineers.Parser.Errors;
using SpaceEngineers.Parser.Interfaces;
using SpaceEngineers.Parser.Models;

namespace SpaceEngineers.Parser.Builders;

internal class BlueprintClassEntryBuilder(ISbcParser<BlueprintClassEntry> parser, IConsoleWriter console)
    : BuilderBase<BlueprintClassEntry>(parser, FILENAMEPATTERN, console)
{
    private const string FILENAMEPATTERN = "BlueprintClasses*.sbc";
    public override Error GeneralError { get; } = ParserError.GeneralBlueprintClassEntryError;
    protected override Error ResultEmpty { get; } = ParserError.NoBlueprintClassEntries;
    public override void AssignData(SBCData data, IList<BlueprintClassEntry> values)
    {
        data.BlueprintClassEntries = values.ToList();
    }
}