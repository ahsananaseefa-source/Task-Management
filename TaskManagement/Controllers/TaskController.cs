using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskManagement.DTOs;
using TaskManagement.Interfaces;

namespace TaskManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;
        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }
        //create task
        [HttpPost]
        public IActionResult CreateTask(TaskDto dto)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = _taskService.CreateTask(dto, userId);
            return Ok(result);
        }
        //get tasks
        [HttpGet]
        public IActionResult GetAllTasks()
        {
            int userId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            bool isAdmin = User.IsInRole("Admin");

            var result = _taskService.GetAllTasks(userId, isAdmin);

            return Ok(result);
        }
        [HttpGet("{id}")]
        public IActionResult GetTaskById(int id)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            bool isAdmin = User.IsInRole("Admin");
            var result = _taskService.GetTaskById(id, userId, isAdmin);
            if (result == null)
                return NotFound(new { message = "task not found" });
            return Ok(result);
        }
        //update task
        [HttpPut("{id}")]
        public IActionResult UpdateTask(int id, UpdateTask dto)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            bool isAdmin = User.IsInRole("Admin");
            var result = _taskService.UpdateTask(id, dto, userId, isAdmin);

            if (result == null)
                return NotFound(new { message = "tasks not found" });
            return Ok(result);
        }
        //delete task

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteTask(int id)
        {
            bool result = _taskService.DeleteTask(id);
            if (!result)
                return NotFound(new { message = "Task not found" });

            return Ok(new { message = "Task deleted successfully" });
        }
    }
}