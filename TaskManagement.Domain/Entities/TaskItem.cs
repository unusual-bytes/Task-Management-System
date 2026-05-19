namespace TaskManagement.Domain.Entities;

public class TaskItem
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime DueDate { get; set; }

    public int ProjectId { get; set; }

    public int StatusId { get; set; }

    public int AssignedUserId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Project? Project { get; set; }

    public Status? Status { get; set; }

    public User? AssignedUser { get; set; }

    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
