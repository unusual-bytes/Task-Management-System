namespace TaskManagementAPI.DTO.Request;

public class CreateProjectWithInitialTaskRequest
{
    public string ProjectName { get; set; } = string.Empty;

    public string ProjectDescription { get; set; } = string.Empty;

    public int OwnerId { get; set; }

    public string TaskTitle { get; set; } = string.Empty;

    public string TaskDescription { get; set; } = string.Empty;

    public DateTime TaskDueDate { get; set; }

    public int StatusId { get; set; }

    public int AssignedUserId { get; set; }
}
