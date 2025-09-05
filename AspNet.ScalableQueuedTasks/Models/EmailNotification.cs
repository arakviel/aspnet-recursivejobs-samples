namespace AspNet.ScalableQueuedTasks.Models;

public class EmailNotification
{
    public int Id { get; set; }
    public string ToEmail { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? SentAt { get; set; }
    public bool IsSent { get; set; } = false;
    public string? ErrorMessage { get; set; }
}