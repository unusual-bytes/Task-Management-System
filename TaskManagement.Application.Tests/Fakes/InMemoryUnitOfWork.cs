using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Tests.Fakes;

public class InMemoryUnitOfWork : IUnitOfWork
{
    public InMemoryUnitOfWork(
        IEnumerable<TaskItem>? tasks = null,
        IEnumerable<User>? users = null,
        IEnumerable<Project>? projects = null,
        IEnumerable<Status>? statuses = null,
        IEnumerable<Comment>? comments = null)
    {
        TaskRepository = new InMemoryTaskRepository(tasks);
        UserRepository = new InMemoryUserRepository(users);
        ProjectRepository = new InMemoryRepository<Project>(projects);
        StatusRepository = new InMemoryRepository<Status>(statuses);
        CommentRepository = new InMemoryRepository<Comment>(comments);
    }

    public InMemoryTaskRepository TaskRepository { get; }

    public InMemoryUserRepository UserRepository { get; }

    public InMemoryRepository<Project> ProjectRepository { get; }

    public InMemoryRepository<Status> StatusRepository { get; }

    public InMemoryRepository<Comment> CommentRepository { get; }

    public int SaveChangesCount { get; private set; }

    public bool TransactionStarted { get; private set; }

    public bool TransactionCommitted { get; private set; }

    public bool TransactionRolledBack { get; private set; }

    public ITaskRepository Tasks => TaskRepository;

    public IUserRepository Users => UserRepository;

    public IRepository<Project> Projects => ProjectRepository;

    public IRepository<Comment> Comments => CommentRepository;

    public IRepository<Status> Statuses => StatusRepository;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SaveChangesCount++;
        return Task.FromResult(1);
    }

    public Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        TransactionStarted = true;
        return Task.CompletedTask;
    }

    public Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        TransactionCommitted = true;
        return Task.CompletedTask;
    }

    public Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        TransactionRolledBack = true;
        return Task.CompletedTask;
    }
}
