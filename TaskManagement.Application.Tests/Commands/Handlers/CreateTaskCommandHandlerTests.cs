using TaskManagement.Application.Commands;
using TaskManagement.Application.Models;
using TaskManagement.Application.Tests.Fakes;

namespace TaskManagement.Application.Tests.Commands.Handlers;

public class CreateTaskCommandHandlerTests
{
    [Fact]
    public async Task HandleAsync_CreatesTask_WhenDataIsValid()
    {
        var unitOfWork = TestData.CreateUnitOfWork();
        var handler = new CreateTaskCommandHandler(unitOfWork);
        var command = new CreateTaskCommand(new CreateTaskDto
        {
            Title = "New task",
            Description = "New description",
            DueDate = DateTime.UtcNow.AddDays(5),
            ProjectId = 1,
            StatusId = 1,
            AssignedUserId = 1
        });

        var result = await handler.HandleAsync(command);

        Assert.Equal("New task", result.Title);
        Assert.Single(unitOfWork.TaskRepository.Items);
        Assert.Equal(1, unitOfWork.SaveChangesCount);
    }
}
