using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Api.DTOs
{
    public class UpdateTaskDto
    {
        [Required(ErrorMessage = "Task title is required")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsCompleted { get; set; }

        [Range(0, 2, ErrorMessage = "Priority must be 0 (Low), 1 (Medium), or 2 (High)")]
        public int Priority { get; set; } = 1;

        public DateTime? DueDate { get; set; }

        [StringLength(50, ErrorMessage = "Category cannot exceed 50 characters")]
        public string? Category { get; set; }
    }
}
