namespace TaskManagement.Mvc.Models
{
    public class TaskItemViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsCompleted { get; set; }
        public int Priority { get; set; }
        public DateTime? DueDate { get; set; }
        public string? Category { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public string PriorityLabel => Priority switch
        {
            0 => "Low",
            1 => "Medium",
            2 => "High",
            _ => "Medium"
        };

        public string PriorityColor => Priority switch
        {
            0 => "#10b981",
            1 => "#f59e0b",
            2 => "#f43f5e",
            _ => "#f59e0b"
        };

        public bool IsOverdue => DueDate.HasValue && !IsCompleted && DueDate.Value < DateTime.UtcNow;
    }

    public class TaskStatsViewModel
    {
        public int Total { get; set; }
        public int Completed { get; set; }
        public int Pending { get; set; }
    }
}
