using FluentResults;
using MediatR;
using SpaceEngineers.Application.Interfaces;

namespace SpaceEngineers.Application.Commands.CubeBlock;

internal class SaveCubeBlockRequestHandler(IRepository repository) : IRequestHandler<SaveCubeBlocksRequest, Result>
{
    public async Task<Result> Handle(SaveCubeBlocksRequest request, CancellationToken cancellationToken)
    {
        var result = await repository.SaveCubeBlocks(request.CubeBlocks);
        if (result.IsFailed)
            return result;

        await repository.UnitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Ok();
    }
}