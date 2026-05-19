using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.Commands;
using TaskManagement.Application.Models;
using TaskManagementAPI.DTO.Request;

namespace TaskManagementAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/projects")]
public class ProjectsController : ControllerBase
{
    private readonly CreateProjectWithInitialTaskCommandHandler _handler;

    public ProjectsController(CreateProjectWithInitialTaskCommandHandler handler)
    {
        _handler = handler;
    }

    [HttpPost("with-initial-task")]
    public async Task<ActionResult<ProjectWithInitialTaskDto>> CreateWithInitialTask(
        CreateProjectWithInitialTaskRequest request,
        CancellationToken cancellationToken)
    {
        var dto = new CreateProjectWithInitialTaskDto
        {
            ProjectName = request.ProjectName,
            ProjectDescription = request.ProjectDescription,
            OwnerId = request.OwnerId,
            TaskTitle = request.TaskTitle,
            TaskDescription = request.TaskDescription,
            TaskDueDate = request.TaskDueDate,
            StatusId = request.StatusId,
            AssignedUserId = request.AssignedUserId
        };

        var result = await _handler.HandleAsync(new CreateProjectWithInitialTaskCommand(dto), cancellationToken);

        return Created($"/api/tasks/{result.Task.Id}", result);
    }
}
