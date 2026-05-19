namespace TaskManagement.Application.Models;

public class ProjectWithInitialTaskDto
{
    public int ProjectId { get; set; }

    public string ProjectName { get; set; } = string.Empty;

    public TaskDto Task { get; set; } = new();
}
