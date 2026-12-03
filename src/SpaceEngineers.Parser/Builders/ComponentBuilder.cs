using FluentResults;
using SpaceEngineers.Application.Interfaces;
using SpaceEngineers.Parser.Errors;
using SpaceEngineers.Parser.Interfaces;
using SpaceEngineers.Parser.Models;

namespace SpaceEngineers.Parser.Builders;

internal class ComponentBuilder(ISbcParser<Component> parser, IConsoleWriter console)
    : BuilderBase<Component>(parser, FILENAMEPATTERN, console)
{
    private const string FILENAMEPATTERN = "Components*.sbc";
    public override Error GeneralError { get; } = ParserError.GeneralComponentError;
    protected override Error ResultEmpty { get; } = ParserError.NoComponents;
    public override void AssignData(SBCData data, IList<Component> values)
    {
        data.Components = values.ToList();
    }
}