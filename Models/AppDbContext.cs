using Microsoft.EntityFrameworkCore;

namespace FriendsWebApp.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<SharedResource> SharedResources { get; set; }
        public DbSet<CommunityEvent> CommunityEvents { get; set; }
        public DbSet<ProjectTask> ProjectTasks { get; set; }
        public DbSet<DiscussionBoard> DiscussionBoards { get; set; }
    }
}