using FluentValidation;
using TaskManagementAPI.DTO.Request;

namespace TaskManagementAPI.Validators;

public class CreateTaskRequestValidator : AbstractValidator<CreateTaskRequest>
{
    public CreateTaskRequestValidator()
    {
        RuleFor(request => request.Title)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(request => request.Description)
            .MaximumLength(1000);

        RuleFor(request => request.DueDate)
            .Must(dueDate => dueDate > DateTime.UtcNow)
            .WithMessage("Due date must be in the future.");

        RuleFor(request => request.ProjectId).GreaterThan(0);
        RuleFor(request => request.StatusId).GreaterThan(0);
        RuleFor(request => request.AssignedUserId).GreaterThan(0);
    }
}
