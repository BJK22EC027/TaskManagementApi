
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using TaskManagementApi.Models;
using TaskManagementApi.Services;

namespace TaskManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;

        // Constructor
        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        // Get All Tasks
        [HttpGet]
        public IActionResult GetAllTasks()
        {
            var tasks = _taskService.GetAll();
            return Ok(tasks);
        }

        // Get Task By ID
        [HttpGet("{id}")]
        public IActionResult GetTaskById(int id)
        {
            var task = _taskService.GetById(id);

            if (task == null)
            {
                return NotFound();
            }

            return Ok(task);
        }

        // Create New Task
        [HttpPost]
        public IActionResult CreateTask(TaskItem task)
        {
            var createdTask = _taskService.Add(task);

            return CreatedAtAction(
                nameof(GetTaskById),
                new { id = createdTask.Id },
                createdTask
            );
        }

        // Update Existing Task
        [HttpPut("{id}")]
        public IActionResult UpdateTask(int id, TaskItem updatedTask)
        {
            var isUpdated = _taskService.Update(id, updatedTask);

            if (!isUpdated)
            {
                return NotFound();
            }

            return NoContent();
        }

        // Delete Task - Admin Only
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteTask(int id)
        {
            var isDeleted = _taskService.Delete(id);

            if (!isDeleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
