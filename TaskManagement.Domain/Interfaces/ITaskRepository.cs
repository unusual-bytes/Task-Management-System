using TaskManagement.Domain.Entities;

namespace TaskManagement.Domain.Interfaces;

public interface ITaskRepository : IRepository<TaskItem>
{
    Task<IReadOnlyList<TaskItem>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default);

    Task<TaskItem?> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default);
}
