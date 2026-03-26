using TaskManagementApi.Helper;

namespace TaskManagementApi.Models
{
    public class Project:BaseSoftDelete
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int OwnerId { get; set; }   
        public User Owner { get; set; }

        public ICollection<ProjectMember> Members { get; set; }

        public ICollection<TaskItem> Tasks { get; set; }
    }
}
