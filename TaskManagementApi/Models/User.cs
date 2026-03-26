using TaskManagementApi.Helper;

namespace TaskManagementApi.Models
{
    public class User : BaseSoftDelete
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public ICollection<Project> Projects { get; set; }

        public ICollection<TaskItem> AssignedTasks { get; set; }
        public ICollection<TaskItem> CreatedTasks { get; set; }
        public ICollection<Comment> Comments { get; set; }

        public ICollection<ProjectMember> ProjectMemberships { get; set; }
    }
}
