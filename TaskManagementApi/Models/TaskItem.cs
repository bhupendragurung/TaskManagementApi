using System.ComponentModel.DataAnnotations;
using TaskManagementApi.Helper;

namespace TaskManagementApi.Models
{
    public class TaskItem : BaseSoftDelete
    {
        public int Id { get; set; }

        public string Title { get; set; }
        public string Description { get; set; }
        public TaskStatus Status { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime DueDate { get; set; }
        public int Priority { get; set; }

        public int ProjectId { get; set; }
        public Project Project { get; set; }

        public int AssignedUserId { get; set; }
        public User AssignedUser { get; set; }

        public int CreatedByUserId { get; set; }  
        public User CreatedByUser { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public ICollection<Comment> Comments { get; set; }
        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
    public enum TaskStatus
    {
        Todo,
        InProgress,
        Completed
    }
}
