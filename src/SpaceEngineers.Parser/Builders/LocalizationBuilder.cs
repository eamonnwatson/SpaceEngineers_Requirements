using FluentResults;
using SpaceEngineers.Application.Interfaces;
using SpaceEngineers.Parser.Errors;
using SpaceEngineers.Parser.Interfaces;
using SpaceEngineers.Parser.Models;

namespace SpaceEngineers.Parser.Builders;

internal class LocalizationBuilder(ISbcParser<Localization> parser, IConsoleWriter console)
    : BuilderBase<Localization>(parser, FILENAMEPATTERN, console)
{
    private const string FILENAMEPATTERN = "Localization\\MyTexts.resx";
    public override Error GeneralError { get; } = ParserError.GeneralLocalizationError;
    protected override Error ResultEmpty { get; } = ParserError.NoLocalization;
    public override void AssignData(SBCData data, IList<Localization> values)
    {
        data.Localizations = values.ToList();
    }
}