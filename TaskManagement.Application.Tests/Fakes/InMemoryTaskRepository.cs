using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Tests.Fakes;

public class InMemoryTaskRepository : InMemoryRepository<TaskItem>, ITaskRepository
{
    public InMemoryTaskRepository(IEnumerable<TaskItem>? tasks = null)
        : base(tasks)
    {
    }

    public Task<IReadOnlyList<TaskItem>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult<IReadOnlyList<TaskItem>>(Items);
    }

    public Task<TaskItem?> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Items.FirstOrDefault(task => task.Id == id));
    }
}
