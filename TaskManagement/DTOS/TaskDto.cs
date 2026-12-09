using System.ComponentModel.DataAnnotations;

namespace TaskManagement.DTOs
{
    public class TaskDto
    {
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

    }
}