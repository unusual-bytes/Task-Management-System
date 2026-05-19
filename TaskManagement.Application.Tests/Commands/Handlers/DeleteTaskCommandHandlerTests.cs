using TaskManagement.Application.Commands;
using TaskManagement.Application.Tests.Fakes;

namespace TaskManagement.Application.Tests.Commands.Handlers;

public class DeleteTaskCommandHandlerTests
{
    [Fact]
    public async Task HandleAsync_DeletesTask_WhenTaskExists()
    {
        var unitOfWork = TestData.CreateUnitOfWorkWithTask();
        var handler = new DeleteTaskCommandHandler(unitOfWork);

        await handler.HandleAsync(new DeleteTaskCommand(1));

        Assert.Empty(unitOfWork.TaskRepository.Items);
        Assert.Equal(1, unitOfWork.SaveChangesCount);
    }
}
