using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Tests.Fakes;

public static class TestData
{
    public static InMemoryUnitOfWork CreateUnitOfWork()
    {
        var user = new User
        {
            Id = 1,
            Username = "demo",
            Email = "demo@example.com",
            PasswordHash = "hash"
        };

        var project = new Project
        {
            Id = 1,
            Name = "Course project",
            Description = "Test project",
            OwnerId = user.Id,
            Owner = user
        };

        var status = new Status
        {
            Id = 1,
            Name = "To Do"
        };

        return new InMemoryUnitOfWork(
            users: new[] { user },
            projects: new[] { project },
            statuses: new[] { status });
    }

    public static InMemoryUnitOfWork CreateUnitOfWorkWithTask()
    {
        var unitOfWork = CreateUnitOfWork();
        var user = unitOfWork.UserRepository.Items[0];
        var project = unitOfWork.ProjectRepository.Items[0];
        var status = unitOfWork.StatusRepository.Items[0];

        unitOfWork.TaskRepository.Items.Add(new TaskItem
        {
            Id = 1,
            Title = "Existing task",
            Description = "Existing description",
            DueDate = DateTime.UtcNow.AddDays(3),
            ProjectId = project.Id,
            Project = project,
            StatusId = status.Id,
            Status = status,
            AssignedUserId = user.Id,
            AssignedUser = user,
            CreatedAt = DateTime.UtcNow
        });

        return unitOfWork;
    }
}
