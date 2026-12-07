using FluentResults;
using SpaceEngineers.Parser.Models;

namespace SpaceEngineers.Parser.Interfaces;

/// <summary>Parses one kind of game data and adds it to the shared <see cref="SBCData"/>.</summary>
public interface IDataBuilder
{
    Error GeneralError { get; }
    Task<Result> BuildDataAsync(SBCData data, string spaceEngineersPath, CancellationToken token);
}