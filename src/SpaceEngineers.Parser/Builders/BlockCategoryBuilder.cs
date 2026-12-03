using FluentResults;
using SpaceEngineers.Application.Interfaces;
using SpaceEngineers.Parser.Errors;
using SpaceEngineers.Parser.Interfaces;
using SpaceEngineers.Parser.Models;

namespace SpaceEngineers.Parser.Builders;

internal class BlockCategoryBuilder : BuilderBase<BlockCategory>
{
    private const string FILENAMEPATTERN = "BlockCategories*.sbc";
    public override Error GeneralError { get; }
    protected override Error ResultEmpty { get; }
    public BlockCategoryBuilder(ISbcParser<BlockCategory> parser, IConsoleWriter console)
        : base(parser, FILENAMEPATTERN, console)
    {
        GeneralError = ParserError.GeneralBlockCategoryError;
        ResultEmpty = ParserError.NoBlockCategories;
    }
    public override void AssignData(SBCData data, IList<BlockCategory> values)
    {
        data.BlockCategories = values.ToList();
    }
}
