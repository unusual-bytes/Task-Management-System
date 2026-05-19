using TaskManagement.Application.Exceptions;
using TaskManagement.Application.Mapping;
using TaskManagement.Application.Models;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Commands;

public sealed record UpdateTaskCommand(int Id, UpdateTaskDto Task);

public class UpdateTaskCommandHandler
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateTaskCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<TaskDto> HandleAsync(UpdateTaskCommand command, CancellationToken cancellationToken = default)
    {
        var task = await _unitOfWork.Tasks.GetByIdWithDetailsAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(TaskItem), command.Id);

        var status = await _unitOfWork.Statuses.GetByIdAsync(command.Task.StatusId, cancellationToken)
            ?? throw new NotFoundException(nameof(Status), command.Task.StatusId);

        var assignedUser = await _unitOfWork.Users.GetByIdAsync(command.Task.AssignedUserId, cancellationToken)
            ?? throw new NotFoundException(nameof(User), command.Task.AssignedUserId);

        task.Title = command.Task.Title;
        task.Description = command.Task.Description;
        task.DueDate = command.Task.DueDate;
        task.StatusId = status.Id;
        task.AssignedUserId = assignedUser.Id;
        task.Status = status;
        task.AssignedUser = assignedUser;

        _unitOfWork.Tasks.Update(task);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return task.ToDto();
    }
}
