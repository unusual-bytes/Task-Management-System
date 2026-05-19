using FluentValidation;
using TaskManagementAPI.DTO.Request;

namespace TaskManagementAPI.Validators;

public class CreateProjectWithInitialTaskRequestValidator : AbstractValidator<CreateProjectWithInitialTaskRequest>
{
    public CreateProjectWithInitialTaskRequestValidator()
    {
        RuleFor(request => request.ProjectName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(request => request.ProjectDescription)
            .MaximumLength(500);

        RuleFor(request => request.OwnerId).GreaterThan(0);

        RuleFor(request => request.TaskTitle)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(request => request.TaskDescription)
            .MaximumLength(1000);

        RuleFor(request => request.TaskDueDate)
            .Must(dueDate => dueDate > DateTime.UtcNow)
            .WithMessage("Task due date must be in the future.");

        RuleFor(request => request.StatusId).GreaterThan(0);
        RuleFor(request => request.AssignedUserId).GreaterThan(0);
    }
}
