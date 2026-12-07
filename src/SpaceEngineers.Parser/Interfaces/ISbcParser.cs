using FluentResults;

namespace SpaceEngineers.Parser.Interfaces;

/// <summary>Parses an SBC (XML) file into models of type <typeparamref name="TObject"/>.</summary>
public interface ISbcParser<TObject> where TObject : IModel
{
    Task<Result<IEnumerable<TObject>>> ParseAsync(string filename, CancellationToken cancellationToken = default);
}