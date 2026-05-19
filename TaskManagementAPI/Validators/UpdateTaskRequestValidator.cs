using FluentValidation;
using TaskManagementAPI.DTO.Request;

namespace TaskManagementAPI.Validators;

public class UpdateTaskRequestValidator : AbstractValidator<UpdateTaskRequest>
{
    public UpdateTaskRequestValidator()
    {
        RuleFor(request => request.Title)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(request => request.Description)
            .MaximumLength(1000);

        RuleFor(request => request.DueDate)
            .Must(dueDate => dueDate > DateTime.UtcNow)
            .WithMessage("Due date must be in the future.");

        RuleFor(request => request.StatusId).GreaterThan(0);
        RuleFor(request => request.AssignedUserId).GreaterThan(0);
    }
}
