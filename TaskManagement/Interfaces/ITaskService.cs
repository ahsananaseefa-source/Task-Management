
using TaskManagement.DTOs;

namespace TaskManagement.Interfaces

{
    public interface ITaskService
    {
        List<ResponseDto> GetAllTasks(int userId, bool isAdmin);

        ResponseDto? GetTaskById(int id, int userId, bool isAdmin);

        ResponseDto CreateTask(TaskDto dto, int userId);

        ResponseDto? UpdateTask(int id, UpdateTask dto, int userId, bool isAdmin);

        bool DeleteTask(int id);
    }
}