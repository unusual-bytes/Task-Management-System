using Microsoft.EntityFrameworkCore.Storage;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Infrastructure.Persistence;
using TaskManagement.Infrastructure.Repository;

namespace TaskManagement.Infrastructure.UOW;

public class UnitOfWork : IUnitOfWork, IDisposable
{
    private readonly TaskManagementDbContext _dbContext;
    private IDbContextTransaction? _transaction;

    public UnitOfWork(TaskManagementDbContext dbContext)
    {
        _dbContext = dbContext;
        Tasks = new TaskRepository(dbContext);
        Users = new UserRepository(dbContext);
        Projects = new Repository<Project>(dbContext);
        Comments = new Repository<Comment>(dbContext);
        Statuses = new Repository<Status>(dbContext);
    }

    public ITaskRepository Tasks { get; }

    public IUserRepository Users { get; }

    public IRepository<Project> Projects { get; }

    public IRepository<Comment> Comments { get; }

    public IRepository<Status> Statuses { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        _transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is null)
        {
            return;
        }

        await _transaction.CommitAsync(cancellationToken);
        await _transaction.DisposeAsync();
        _transaction = null;
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is null)
        {
            return;
        }

        await _transaction.RollbackAsync(cancellationToken);
        await _transaction.DisposeAsync();
        _transaction = null;
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _dbContext.Dispose();
    }
}
