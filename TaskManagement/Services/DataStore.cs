using TaskManagement.Models;

namespace TaskManagement.Services
{
    public class DataStore
    {
        public List<User> Users { get; set; } = new List<User>(); //empty list to store user

        public List<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    }
}