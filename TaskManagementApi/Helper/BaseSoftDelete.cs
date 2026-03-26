namespace TaskManagementApi.Helper
{
    public abstract class BaseSoftDelete
    {
        public bool IsDeleted { get; set; } = false;
        public bool IsDeletedBy { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
