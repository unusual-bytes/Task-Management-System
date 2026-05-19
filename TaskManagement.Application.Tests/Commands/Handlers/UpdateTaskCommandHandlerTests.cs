using TaskManagement.Application.Commands;
using TaskManagement.Application.Models;
using TaskManagement.Application.Tests.Fakes;

namespace TaskManagement.Application.Tests.Commands.Handlers;

public class UpdateTaskCommandHandlerTests
{
    [Fact]
    public async Task HandleAsync_UpdatesTask_WhenTaskExists()
    {
        var unitOfWork = TestData.CreateUnitOfWorkWithTask();
        var handler = new UpdateTaskCommandHandler(unitOfWork);
        var command = new UpdateTaskCommand(1, new UpdateTaskDto
        {
            Title = "Updated task",
            Description = "Updated description",
            DueDate = DateTime.UtcNow.AddDays(7),
            StatusId = 1,
            AssignedUserId = 1
        });

        var result = await handler.HandleAsync(command);

        Assert.Equal("Updated task", result.Title);
        Assert.Equal("Updated description", unitOfWork.TaskRepository.Items[0].Description);
        Assert.Equal(1, unitOfWork.SaveChangesCount);
    }
}
