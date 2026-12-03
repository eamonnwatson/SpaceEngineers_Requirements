using FluentResults;
using SpaceEngineers.Application.Interfaces;
using SpaceEngineers.Parser.Errors;
using SpaceEngineers.Parser.Interfaces;
using SpaceEngineers.Parser.Models;

namespace SpaceEngineers.Parser.Builders;

internal class PhysicalItemBuilder(ISbcParser<PhysicalItem> parser, IConsoleWriter console)
    : BuilderBase<PhysicalItem>(parser, FILENAMEPATTERN, console)
{
    private const string FILENAMEPATTERN = "PhysicalItems*.sbc";
    public override Error GeneralError { get; } = ParserError.GeneralPhysicalItemError;
    protected override Error ResultEmpty { get; } = ParserError.NoPhysicalItems;
    public override void AssignData(SBCData data, IList<PhysicalItem> values)
    {
        data.PhysicalItems = values.ToList();
    }
}