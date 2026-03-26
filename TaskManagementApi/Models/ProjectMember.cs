namespace TaskManagementApi.Models
{
    public class ProjectMember
    {
        public Project Project { get; set; }
        public int ProjectId { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }

        public DateTime JoinedAt { get; set; }
        public Role Role { get; set; }
    }
    public enum Role
    {
        Owner,
        Admin,
        Member
    }
}
