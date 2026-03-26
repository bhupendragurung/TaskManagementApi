namespace TaskManagementApi.Models
{
    public class AuditLog
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public string Action { get; set; } // Create, Update, Delete

        public string EntityName { get; set; } 

        public int EntityId { get; set; }

        public string Changes { get; set; } // JSON (before/after)

        public DateTime Timestamp { get; set; }
    }
}
