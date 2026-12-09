using TaskManagement.DTOs;
using TaskManagement.Interfaces;
using TaskManagement.Models;
using System.Linq;

namespace TaskManagement.Services
{
    public class TaskService : ITaskService
    {
        private readonly DataStore _store;
        public TaskService(DataStore store)
        {
            _store = store;
        }

        public ResponseDto CreateTask(TaskDto dto, int userId)
        {
            var task = new TaskItem
            {
                Id = _store.Tasks.Count + 1,
                Title = dto.Title,
                Description = dto.Description,
                Status = Models.TaskStatus.Pending,
                UserId = userId
            };
            _store.Tasks.Add(task);

            return new ResponseDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status,
                UserId = task.UserId
            };
        }

        public List<ResponseDto> GetAllTasks(int userId, bool isAdmin)
        {
            var tasks = isAdmin
                ? _store.Tasks
                : _store.Tasks.Where(t => t.UserId == userId).ToList();

            return tasks.Select(t => new ResponseDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                UserId = t.UserId
            }).ToList();
        }

        public ResponseDto? GetTaskById(int id, int userId, bool isAdmin)
        {
            var task = _store.Tasks.FirstOrDefault(t => t.Id == id);

            if (task == null)
                return null;

            if (!isAdmin && task.UserId != userId)
                return null;

            return new ResponseDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status,
                UserId = task.UserId
            };
        }

        public ResponseDto? UpdateTask(
            int id,
            UpdateTask dto,
            int userId,
            bool isAdmin)
        {
            var task = _store.Tasks.FirstOrDefault(t => t.Id == id);

            if (task == null)
                return null;

            if (!isAdmin && task.UserId != userId)
                return null;

            task.Title = dto.Title;
            task.Description = dto.Description;
            task.Status = dto.Status;

            return new ResponseDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status,
                UserId = task.UserId
            };
        }

        public bool DeleteTask(int id)
        {
            var task = _store.Tasks.FirstOrDefault(t => t.Id == id);

            if (task == null)
                return false;

            _store.Tasks.Remove(task);

            return true;
        }


    }
}