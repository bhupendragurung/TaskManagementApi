using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using TaskManagementApi.Models;
using TaskManagementApi.Services;

namespace TaskManagementApi.Data
{
    public class AppDbContext : DbContext
    {
        private readonly ICurrentUserService _currentUserService;

        public AppDbContext(DbContextOptions<AppDbContext> options ,ICurrentUserService currentUserService) : base(options)
        {
            _currentUserService = currentUserService;
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configure relationships and constraints here if needed
            configureUser(modelBuilder);
            ConfigureProject(modelBuilder);
            ConfigureProjectMember(modelBuilder);
            ConfigureTask(modelBuilder);
            ConfigureComment(modelBuilder);

        }
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var auditLogs = new List<AuditLog>();

            var userId = _currentUserService.GetUserId();

            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.Entity is AuditLog)
                    continue;

                if (entry.State == EntityState.Added ||
                    entry.State == EntityState.Modified ||
                    entry.State == EntityState.Deleted)
                {
                    var auditLog = new AuditLog
                    {
                        UserId = userId,
                        EntityName = entry.Entity.GetType().Name,
                        Timestamp = DateTime.UtcNow
                    };

                    if (entry.State == EntityState.Added)
                    {
                        auditLog.Action = "Create";
                        auditLog.EntityId = GetPrimaryKey(entry);
                        auditLog.Changes = SerializeValues(entry.CurrentValues);
                    }
                    else if (entry.State == EntityState.Modified)
                    {
                        auditLog.Action = "Update";
                        auditLog.EntityId = GetPrimaryKey(entry);

                        var changes = GetChanges(entry);
                        auditLog.Changes = System.Text.Json.JsonSerializer.Serialize(changes);
                    }
                    else if (entry.State == EntityState.Deleted)
                    {
                        auditLog.Action = "Delete";
                        auditLog.EntityId = GetPrimaryKey(entry);
                    }

                    auditLogs.Add(auditLog);
                }
            }

            var result = await base.SaveChangesAsync(cancellationToken);

            if (auditLogs.Any())
            {
                await AuditLogs.AddRangeAsync(auditLogs);
                await base.SaveChangesAsync(cancellationToken);
            }

            return result;
        }
        private int GetPrimaryKey(EntityEntry entry)
        {
            return (int)entry.Properties
                .First(p => p.Metadata.IsPrimaryKey())
                .CurrentValue;
        }
        private Dictionary<string, object> GetChanges(EntityEntry entry)
        {
            var changes = new Dictionary<string, object>();

            foreach (var prop in entry.Properties)
            {
                if (!Equals(prop.OriginalValue, prop.CurrentValue))
                {
                    changes[prop.Metadata.Name] = new
                    {
                        old = prop.OriginalValue,
                        @new = prop.CurrentValue
                    };
                }
            }

            return changes;
        }
        private string SerializeValues(PropertyValues values)
        {
            var dict = values.Properties
                .ToDictionary(p => p.Name, p => values[p]);

            return System.Text.Json.JsonSerializer.Serialize(dict);
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectMember> ProjectMembers { get; set; }
        public DbSet<TaskItem> Tasks { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        private void ConfigureProjectMember(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProjectMember>()
                 .HasKey(pm => new { pm.ProjectId, pm.UserId });

            modelBuilder.Entity<ProjectMember>()
                .HasOne(pm => pm.Project)
                .WithMany(p => p.Members)
                .HasForeignKey(pm => pm.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProjectMember>()
                .HasOne(pm => pm.User)
                .WithMany(u => u.ProjectMemberships)
                .HasForeignKey(pm => pm.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<ProjectMember>()
        .Property(pm => pm.Role)
        .IsRequired();

            modelBuilder.Entity<ProjectMember>()
                .HasIndex(pm => pm.UserId);

        }
        private void ConfigureComment(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Comment>()
                .HasOne(c => c.Task)
                .WithMany(t => t.Comments)
                .HasForeignKey(c => c.TaskId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Comment>()
                .HasOne(u => u.User)
                .WithMany(User => User.Comments)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Comment>()
                .Property(c => c.Content)
                .IsRequired()
                .HasMaxLength(500);
            modelBuilder.Entity<Comment>()
                .HasQueryFilter(c => !c.IsDeleted);

        }
        private void ConfigureTask(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TaskItem>()
       .HasOne(t => t.Project)
       .WithMany(p => p.Tasks)
       .HasForeignKey(t => t.ProjectId)
       .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TaskItem>()
                .HasOne(t => t.AssignedUser)
                .WithMany(u => u.AssignedTasks)
                .HasForeignKey(t => t.AssignedUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TaskItem>()
                .HasOne(t => t.CreatedByUser)
.WithMany(u => u.CreatedTasks)
                .HasForeignKey(t => t.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TaskItem>()
                .Property(t => t.Title)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<TaskItem>()
                .Property(t => t.Status)
                .IsRequired();

            modelBuilder.Entity<TaskItem>()
                .Property(t => t.RowVersion)
                .IsRowVersion(); 

            modelBuilder.Entity<TaskItem>()
                .HasIndex(t => t.ProjectId);

            modelBuilder.Entity<TaskItem>()
                .HasIndex(t => t.AssignedUserId);
            modelBuilder.Entity<TaskItem>()
               .HasQueryFilter(t => !t.IsDeleted);
        }
        private void ConfigureProject(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Project>()
                    .HasOne(p => p.Owner)
                    .WithMany(u => u.Projects)
                    .HasForeignKey(p => p.OwnerId)
                    .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Project>()
                .Property(p => p.Title)
                .IsRequired()
                .HasMaxLength(200);

            modelBuilder.Entity<Project>()
                .HasIndex(p => p.OwnerId);
            modelBuilder.Entity<Project>()
               .HasQueryFilter(p => !p.IsDeleted);


        }
        private void configureUser(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .Property(u => u.Email)
                .IsRequired();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
            modelBuilder.Entity<User>()
                .Property(u => u.Name)
                .HasMaxLength(50);
            modelBuilder.Entity<User>()
               .HasQueryFilter(u => !u.IsDeleted);
        }
    }


}