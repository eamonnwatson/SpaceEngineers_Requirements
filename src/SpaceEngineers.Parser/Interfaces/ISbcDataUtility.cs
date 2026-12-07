using FluentResults;
using SpaceEngineers.Parser.Models;

namespace SpaceEngineers.Parser.Interfaces;

/// <summary>Reads all raw game definitions from an installation.</summary>
public interface ISbcDataUtility
{
    /// <param name="spaceEngineersPath">The installation root; data is read from <c>Content\Data</c>.</param>
    Task<Result<SBCData>> GetRawDataAsync(string spaceEngineersPath, CancellationToken token = default);
}