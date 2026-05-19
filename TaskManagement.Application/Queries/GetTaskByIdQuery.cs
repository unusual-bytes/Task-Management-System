using TaskManagement.Application.Exceptions;
using TaskManagement.Application.Mapping;
using TaskManagement.Application.Models;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Queries;

public sealed record GetTaskByIdQuery(int Id);

public class GetTaskByIdQueryHandler
{
    private readonly IUnitOfWork _unitOfWork;

    public GetTaskByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<TaskDto> HandleAsync(GetTaskByIdQuery query, CancellationToken cancellationToken = default)
    {
        var task = await _unitOfWork.Tasks.GetByIdWithDetailsAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(TaskItem), query.Id);

        return task.ToDto();
    }
}
