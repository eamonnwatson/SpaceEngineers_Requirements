using FluentResults;

namespace SpaceEngineers.Application.Interfaces;

/// <summary>Finds the Space Engineers installation.</summary>
public interface ISpaceEngineersLocator
{
    /// <returns>The installation root, or a failure if it cannot be found.</returns>
    Result<string> GetLocation();
}