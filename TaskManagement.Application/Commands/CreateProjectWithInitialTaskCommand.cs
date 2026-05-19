using TaskManagement.Application.Exceptions;
using TaskManagement.Application.Mapping;
using TaskManagement.Application.Models;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Commands;

public sealed record CreateProjectWithInitialTaskCommand(CreateProjectWithInitialTaskDto Project);

public class CreateProjectWithInitialTaskCommandHandler
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateProjectWithInitialTaskCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ProjectWithInitialTaskDto> HandleAsync(CreateProjectWithInitialTaskCommand command, CancellationToken cancellationToken = default)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var owner = await _unitOfWork.Users.GetByIdAsync(command.Project.OwnerId, cancellationToken)
                ?? throw new NotFoundException(nameof(User), command.Project.OwnerId);

            var status = await _unitOfWork.Statuses.GetByIdAsync(command.Project.StatusId, cancellationToken)
                ?? throw new NotFoundException(nameof(Status), command.Project.StatusId);

            var assignedUser = await _unitOfWork.Users.GetByIdAsync(command.Project.AssignedUserId, cancellationToken)
                ?? throw new NotFoundException(nameof(User), command.Project.AssignedUserId);

            var project = new Project
            {
                Name = command.Project.ProjectName,
                Description = command.Project.ProjectDescription,
                OwnerId = owner.Id,
                Owner = owner,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Projects.AddAsync(project, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var task = new TaskItem
            {
                Title = command.Project.TaskTitle,
                Description = command.Project.TaskDescription,
                DueDate = command.Project.TaskDueDate,
                ProjectId = project.Id,
                Project = project,
                StatusId = status.Id,
                Status = status,
                AssignedUserId = assignedUser.Id,
                AssignedUser = assignedUser,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Tasks.AddAsync(task, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return new ProjectWithInitialTaskDto
            {
                ProjectId = project.Id,
                ProjectName = project.Name,
                Task = task.ToDto()
            };
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}
