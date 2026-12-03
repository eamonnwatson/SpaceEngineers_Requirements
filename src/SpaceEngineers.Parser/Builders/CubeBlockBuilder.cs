using FluentResults;
using SpaceEngineers.Application.Interfaces;
using SpaceEngineers.Parser.Errors;
using SpaceEngineers.Parser.Interfaces;
using SpaceEngineers.Parser.Models;

namespace SpaceEngineers.Parser.Builders;

internal class CubeBlockBuilder(ISbcParser<CubeBlock> parser, IConsoleWriter console)
    : BuilderBase<CubeBlock>(parser, FILENAMEPATTERN, console)
{
    private const string FILENAMEPATTERN = "CubeBlocks\\CubeBlocks*.sbc";
    public override Error GeneralError { get; } = ParserError.GeneralCubeBlockError;
    protected override Error ResultEmpty { get; } = ParserError.NoCubeBlock;
    public override void AssignData(SBCData data, IList<CubeBlock> values)
    {
        data.CubeBlocks = values.ToList();
    }
}