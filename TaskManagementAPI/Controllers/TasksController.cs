using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.Commands;
using TaskManagement.Application.Models;
using TaskManagement.Application.Queries;
using TaskManagementAPI.DTO.Request;

namespace TaskManagementAPI.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly GetAllTasksQueryHandler _getAllTasksQueryHandler;
    private readonly GetTaskByIdQueryHandler _getTaskByIdQueryHandler;
    private readonly CreateTaskCommandHandler _createTaskCommandHandler;
    private readonly UpdateTaskCommandHandler _updateTaskCommandHandler;
    private readonly DeleteTaskCommandHandler _deleteTaskCommandHandler;

    public TasksController(
        GetAllTasksQueryHandler getAllTasksQueryHandler,
        GetTaskByIdQueryHandler getTaskByIdQueryHandler,
        CreateTaskCommandHandler createTaskCommandHandler,
        UpdateTaskCommandHandler updateTaskCommandHandler,
        DeleteTaskCommandHandler deleteTaskCommandHandler)
    {
        _getAllTasksQueryHandler = getAllTasksQueryHandler;
        _getTaskByIdQueryHandler = getTaskByIdQueryHandler;
        _createTaskCommandHandler = createTaskCommandHandler;
        _updateTaskCommandHandler = updateTaskCommandHandler;
        _deleteTaskCommandHandler = deleteTaskCommandHandler;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TaskDto>>> GetAll(CancellationToken cancellationToken)
    {
        var tasks = await _getAllTasksQueryHandler.HandleAsync(new GetAllTasksQuery(), cancellationToken);

        return Ok(tasks);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TaskDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var task = await _getTaskByIdQueryHandler.HandleAsync(new GetTaskByIdQuery(id), cancellationToken);

        return Ok(task);
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<TaskDto>> Create(CreateTaskRequest request, CancellationToken cancellationToken)
    {
        var dto = new CreateTaskDto
        {
            Title = request.Title,
            Description = request.Description,
            DueDate = request.DueDate,
            ProjectId = request.ProjectId,
            StatusId = request.StatusId,
            AssignedUserId = request.AssignedUserId
        };

        var task = await _createTaskCommandHandler.HandleAsync(new CreateTaskCommand(dto), cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<TaskDto>> Update(int id, UpdateTaskRequest request, CancellationToken cancellationToken)
    {
        var dto = new UpdateTaskDto
        {
            Title = request.Title,
            Description = request.Description,
            DueDate = request.DueDate,
            StatusId = request.StatusId,
            AssignedUserId = request.AssignedUserId
        };

        var task = await _updateTaskCommandHandler.HandleAsync(new UpdateTaskCommand(id, dto), cancellationToken);

        return Ok(task);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _deleteTaskCommandHandler.HandleAsync(new DeleteTaskCommand(id), cancellationToken);

        return NoContent();
    }
}
