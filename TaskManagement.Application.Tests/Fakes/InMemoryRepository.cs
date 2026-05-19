using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Tests.Fakes;

public class InMemoryRepository<T> : IRepository<T> where T : class
{
    private int _nextId;

    public InMemoryRepository(IEnumerable<T>? items = null)
    {
        Items = items?.ToList() ?? new List<T>();
        _nextId = Items.Select(GetId).DefaultIfEmpty(0).Max() + 1;
    }

    public List<T> Items { get; }

    public Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult<IReadOnlyList<T>>(Items);
    }

    public Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Items.FirstOrDefault(item => GetId(item) == id));
    }

    public Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        if (GetId(entity) == 0)
        {
            SetId(entity, _nextId++);
        }

        Items.Add(entity);

        return Task.CompletedTask;
    }

    public void Update(T entity)
    {
    }

    public void Delete(T entity)
    {
        Items.Remove(entity);
    }

    private static int GetId(T entity)
    {
        return (int)(typeof(T).GetProperty("Id")?.GetValue(entity) ?? 0);
    }

    private static void SetId(T entity, int id)
    {
        typeof(T).GetProperty("Id")?.SetValue(entity, id);
    }
}
