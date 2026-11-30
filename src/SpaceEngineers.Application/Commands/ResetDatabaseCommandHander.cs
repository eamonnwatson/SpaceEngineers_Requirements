using MediatR;
using SpaceEngineers.Application.Interfaces;

namespace SpaceEngineers.Application.Commands;

internal class ResetDatabaseCommandHander(IUnitOfWork unitOfWork) : IRequestHandler<ResetDatabaseCommand>
{
    public async Task Handle(ResetDatabaseCommand request, CancellationToken cancellationToken)
    {
        await unitOfWork.PrepareDatabase();
    }
}
