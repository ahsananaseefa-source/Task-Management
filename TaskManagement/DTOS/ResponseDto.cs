using TaskManagement.Models;
namespace TaskManagement.DTOs
{
    public class ResponseDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public Models.TaskStatus Status { get; set; }

        public int UserId { get; set; }
    }
}