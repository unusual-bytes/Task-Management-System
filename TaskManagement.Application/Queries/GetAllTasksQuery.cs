using TaskManagement.Application.Mapping;
using TaskManagement.Application.Models;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Queries;

public sealed record GetAllTasksQuery;

public class GetAllTasksQueryHandler
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllTasksQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<TaskDto>> HandleAsync(GetAllTasksQuery query, CancellationToken cancellationToken = default)
    {
        var tasks = await _unitOfWork.Tasks.GetAllWithDetailsAsync(cancellationToken);

        return tasks.Select(task => task.ToDto()).ToList();
    }
}
