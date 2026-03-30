using Microsoft.AspNetCore.Mvc;
using TaskManagement.Api.DTOs;
using TaskManagement.Api.Services;

namespace TaskManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        // GET: api/tasks
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskItemDto>>> GetTasks()
        {
            var tasks = await _taskService.GetAllTasksAsync();
            return Ok(tasks);
        }

        // GET: api/tasks/stats
        [HttpGet("stats")]
        public async Task<ActionResult<TaskStatsDto>> GetStats()
        {
            var stats = await _taskService.GetTaskStatsAsync();
            return Ok(stats);
        }

        // GET: api/tasks/completed
        [HttpGet("completed")]
        public async Task<ActionResult<IEnumerable<TaskItemDto>>> GetCompletedTasks()
        {
            var tasks = await _taskService.GetCompletedTasksAsync();
            return Ok(tasks);
        }

        // GET: api/tasks/pending
        [HttpGet("pending")]
        public async Task<ActionResult<IEnumerable<TaskItemDto>>> GetPendingTasks()
        {
            var tasks = await _taskService.GetPendingTasksAsync();
            return Ok(tasks);
        }

        // GET: api/tasks/search?q=term
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<TaskItemDto>>> SearchTasks([FromQuery] string q)
        {
            if (string.IsNullOrWhiteSpace(q))
            {
                return BadRequest(new { message = "Search query 'q' is required." });
            }

            var tasks = await _taskService.SearchTasksAsync(q);
            return Ok(tasks);
        }

        // GET: api/tasks/priority/2
        [HttpGet("priority/{level}")]
        public async Task<ActionResult<IEnumerable<TaskItemDto>>> GetTasksByPriority(int level)
        {
            if (level < 0 || level > 2)
            {
                return BadRequest(new { message = "Priority must be 0 (Low), 1 (Medium), or 2 (High)." });
            }

            var tasks = await _taskService.GetTasksByPriorityAsync(level);
            return Ok(tasks);
        }

        // GET: api/tasks/category/Work
        [HttpGet("category/{name}")]
        public async Task<ActionResult<IEnumerable<TaskItemDto>>> GetTasksByCategory(string name)
        {
            var tasks = await _taskService.GetTasksByCategoryAsync(name);
            return Ok(tasks);
        }

        // GET: api/tasks/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TaskItemDto>> GetTask(int id)
        {
            var task = await _taskService.GetTaskByIdAsync(id);

            if (task == null)
            {
                return NotFound(new { message = $"Task with ID {id} not found." });
            }

            return Ok(task);
        }

        // POST: api/tasks
        [HttpPost]
        public async Task<ActionResult<TaskItemDto>> CreateTask(CreateTaskDto createDto)
        {
            var task = await _taskService.CreateTaskAsync(createDto);
            return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
        }

        // PUT: api/tasks/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, UpdateTaskDto updateDto)
        {
            var task = await _taskService.UpdateTaskAsync(id, updateDto);

            if (task == null)
            {
                return NotFound(new { message = $"Task with ID {id} not found." });
            }

            return Ok(task);
        }

        // PATCH: api/tasks/5/toggle
        [HttpPatch("{id}/toggle")]
        public async Task<IActionResult> ToggleTask(int id)
        {
            var task = await _taskService.ToggleTaskAsync(id);

            if (task == null)
            {
                return NotFound(new { message = $"Task with ID {id} not found." });
            }

            return Ok(task);
        }

        // DELETE: api/tasks/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var success = await _taskService.DeleteTaskAsync(id);

            if (!success)
            {
                return NotFound(new { message = $"Task with ID {id} not found." });
            }

            return NoContent();
        }
    }
}
