using FluentResults;
using SpaceEngineers.Application.Interfaces;
using SpaceEngineers.Parser.Errors;
using SpaceEngineers.Parser.Interfaces;
using SpaceEngineers.Parser.Models;

namespace SpaceEngineers.Parser.Builders;

internal class BlockCategoryBuilder(ISbcParser<BlockCategory> parser, IConsoleWriter console)
    : BuilderBase<BlockCategory>(parser, FILENAMEPATTERN, console)
{
    private const string FILENAMEPATTERN = "BlockCategories*.sbc";
    public override Error GeneralError { get; } = ParserError.GeneralBlockCategoryError;
    protected override Error ResultEmpty { get; } = ParserError.NoBlockCategories;
    public override void AssignData(SBCData data, IList<BlockCategory> values)
    {
        data.BlockCategories = values.ToList();
    }
}
