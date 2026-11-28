using FluentResults;
using MediatR;
using SpaceEngineers.Application.Interfaces;

namespace SpaceEngineers.Application.Commands.PhysicalItem;

internal class SavePhysicalItemsRequestHandler(IRepository repository) : IRequestHandler<SavePhysicalItemsRequest, Result>
{
    private readonly IRepository repository = repository;

    public async Task<Result> Handle(SavePhysicalItemsRequest request, CancellationToken cancellationToken)
    {
        await repository.SavePhysicalItems(request.PhysicalItems);
        await repository.UnitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok();
    }
}