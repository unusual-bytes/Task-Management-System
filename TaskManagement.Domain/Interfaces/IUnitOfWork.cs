using TaskManagement.Domain.Entities;

namespace TaskManagement.Domain.Interfaces;

public interface IUnitOfWork
{
    ITaskRepository Tasks { get; }

    IUserRepository Users { get; }

    IRepository<Project> Projects { get; }

    IRepository<Comment> Comments { get; }

    IRepository<Status> Statuses { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task BeginTransactionAsync(CancellationToken cancellationToken = default);

    Task CommitTransactionAsync(CancellationToken cancellationToken = default);

    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
