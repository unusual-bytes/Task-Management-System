using Microsoft.EntityFrameworkCore;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Infrastructure.Persistence;

namespace TaskManagement.Infrastructure.Repository;

public class TaskRepository : Repository<TaskItem>, ITaskRepository
{
    public TaskRepository(TaskManagementDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<IReadOnlyList<TaskItem>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default)
    {
        return await DbContext.TaskItems
            .AsNoTracking()
            .Include(task => task.Project)
            .Include(task => task.Status)
            .Include(task => task.AssignedUser)
            .Include(task => task.Comments)
                .ThenInclude(comment => comment.User)
            .OrderBy(task => task.DueDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<TaskItem?> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await DbContext.TaskItems
            .Include(task => task.Project)
            .Include(task => task.Status)
            .Include(task => task.AssignedUser)
            .Include(task => task.Comments)
                .ThenInclude(comment => comment.User)
            .FirstOrDefaultAsync(task => task.Id == id, cancellationToken);
    }
}
