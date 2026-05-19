namespace TaskManagement.Application.Models;

public class TaskDto
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime DueDate { get; set; }

    public int ProjectId { get; set; }

    public int StatusId { get; set; }

    public string? StatusName { get; set; }

    public int AssignedUserId { get; set; }

    public string? AssignedUsername { get; set; }

    public DateTime CreatedAt { get; set; }
}
