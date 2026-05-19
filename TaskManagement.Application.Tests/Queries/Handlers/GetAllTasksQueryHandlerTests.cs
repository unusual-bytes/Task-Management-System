using TaskManagement.Application.Queries;
using TaskManagement.Application.Tests.Fakes;

namespace TaskManagement.Application.Tests.Queries.Handlers;

public class GetAllTasksQueryHandlerTests
{
    [Fact]
    public async Task HandleAsync_ReturnsAllTasks()
    {
        var unitOfWork = TestData.CreateUnitOfWorkWithTask();
        var handler = new GetAllTasksQueryHandler(unitOfWork);

        var result = await handler.HandleAsync(new GetAllTasksQuery());

        Assert.Single(result);
        Assert.Equal("Existing task", result[0].Title);
    }
}
