using TaskManagement.Application.Exceptions;
using TaskManagement.Application.Mapping;
using TaskManagement.Application.Models;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Commands;

public sealed record CreateTaskCommand(CreateTaskDto Task);

public class CreateTaskCommandHandler
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateTaskCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<TaskDto> HandleAsync(CreateTaskCommand command, CancellationToken cancellationToken = default)
    {
        var project = await _unitOfWork.Projects.GetByIdAsync(command.Task.ProjectId, cancellationToken)
            ?? throw new NotFoundException(nameof(Project), command.Task.ProjectId);

        var status = await _unitOfWork.Statuses.GetByIdAsync(command.Task.StatusId, cancellationToken)
            ?? throw new NotFoundException(nameof(Status), command.Task.StatusId);

        var assignedUser = await _unitOfWork.Users.GetByIdAsync(command.Task.AssignedUserId, cancellationToken)
            ?? throw new NotFoundException(nameof(User), command.Task.AssignedUserId);

        var task = new TaskItem
        {
            Title = command.Task.Title,
            Description = command.Task.Description,
            DueDate = command.Task.DueDate,
            ProjectId = project.Id,
            StatusId = status.Id,
            AssignedUserId = assignedUser.Id,
            CreatedAt = DateTime.UtcNow,
            Project = project,
            Status = status,
            AssignedUser = assignedUser
        };

        await _unitOfWork.Tasks.AddAsync(task, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return task.ToDto();
    }
}
