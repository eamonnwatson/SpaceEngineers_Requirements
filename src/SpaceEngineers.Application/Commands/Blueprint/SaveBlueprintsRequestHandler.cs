using FluentResults;
using MediatR;
using SpaceEngineers.Application.Interfaces;

namespace SpaceEngineers.Application.Commands.Blueprint;

internal class SaveBlueprintsRequestHandler(IRepository repository) : IRequestHandler<SaveBlueprintRequest, Result>
{
    public async Task<Result> Handle(SaveBlueprintRequest request, CancellationToken cancellationToken)
    {
        var result = await repository.SaveBlueprints(request.Blueprints);
        if (result.IsFailed)
            return result;

        await repository.UnitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Ok();
    }
}