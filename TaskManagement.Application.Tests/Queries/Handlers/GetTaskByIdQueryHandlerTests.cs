using TaskManagement.Application.Queries;
using TaskManagement.Application.Tests.Fakes;

namespace TaskManagement.Application.Tests.Queries.Handlers;

public class GetTaskByIdQueryHandlerTests
{
    [Fact]
    public async Task HandleAsync_ReturnsTask_WhenTaskExists()
    {
        var unitOfWork = TestData.CreateUnitOfWorkWithTask();
        var handler = new GetTaskByIdQueryHandler(unitOfWork);

        var result = await handler.HandleAsync(new GetTaskByIdQuery(1));

        Assert.Equal(1, result.Id);
        Assert.Equal("To Do", result.StatusName);
    }
}
