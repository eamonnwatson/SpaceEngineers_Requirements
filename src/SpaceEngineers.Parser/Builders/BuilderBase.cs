using FluentResults;
using SpaceEngineers.Application.Interfaces;
using SpaceEngineers.Parser.Errors;
using SpaceEngineers.Parser.Interfaces;
using SpaceEngineers.Parser.Models;

namespace SpaceEngineers.Parser.Builders;

internal abstract class BuilderBase<T>(ISbcParser<T> parser, string fileNamePattern, IConsoleWriter console) : IDataBuilder where T : IModel
{
    protected ISbcParser<T> Parser { get; init; } = parser;
    protected string FileNamePattern { get; init; } = fileNamePattern;
    protected abstract Error ResultEmpty { get; }
    public abstract Error GeneralError { get; }

    public async Task<Result> BuildDataAsync(SBCData data, string spaceEngineersPath, CancellationToken token = default)
    {
        try
        {
            var files = Directory.GetFiles(spaceEngineersPath, FileNamePattern);
            var listOfT = new List<T>();

            foreach (var file in files)
            {
                console.Output("Parsing {0}", new FileInfo(file).Name);

                var parserResult = await Parser.ParseAsync(file, token);

                if (parserResult.IsFailed)
                    return parserResult.ToResult();

                listOfT.AddRange(parserResult.Value);
            }

            if (listOfT.Count == 0)
                return Result.Fail(ResultEmpty);


            AssignData(data, listOfT);

            return Result.Ok();

        }
        catch (DirectoryNotFoundException ex)
        {
            return Result.Fail(ParserError.DirectoryNotFound.CausedBy(ex));
        }
        catch (Exception ex)
        {
            return Result.Fail(ParserError.ParsingError.CausedBy(ex));
        }
    }

    public abstract void AssignData(SBCData data, IList<T> values);
}