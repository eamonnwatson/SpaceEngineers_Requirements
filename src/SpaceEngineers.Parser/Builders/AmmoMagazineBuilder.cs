using FluentResults;
using SpaceEngineers.Application.Interfaces;
using SpaceEngineers.Parser.Errors;
using SpaceEngineers.Parser.Interfaces;
using SpaceEngineers.Parser.Models;

namespace SpaceEngineers.Parser.Builders;

internal class AmmoMagazineBuilder(ISbcParser<AmmoMagazine> parser, IConsoleWriter console)
    : BuilderBase<AmmoMagazine>(parser, FILENAMEPATTERN, console)
{
    private const string FILENAMEPATTERN = "AmmoMagazines.sbc";
    protected override Error ResultEmpty { get; } = ParserError.NoAmmoMagazine;
    public override Error GeneralError { get; } = ParserError.GeneralAmmoError;
    public override void AssignData(SBCData data, IList<AmmoMagazine> values)
    {
        data.AmmoMagazines = values.ToList();
    }
}