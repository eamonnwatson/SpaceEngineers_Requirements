using FluentResults;
using MediatR;
using SpaceEngineers.Application.Interfaces;

namespace SpaceEngineers.Application.Commands.PhysicalItem;

internal class SavePhysicalItemsRequestHandler(IRepository repository) : IRequestHandler<SavePhysicalItemsRequest, Result>
{
    public async Task<Result> Handle(SavePhysicalItemsRequest request, CancellationToken cancellationToken)
    {
        var result = await repository.SavePhysicalItems(request.PhysicalItems);
        if (result.IsFailed)
            return result;

        await repository.UnitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Ok();
    }
}