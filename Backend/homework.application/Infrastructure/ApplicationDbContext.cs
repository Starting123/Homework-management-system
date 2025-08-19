using Microsoft.EntityFrameworkCore;
using homework.application.Entities;

namespace homework.application.Infrastructure;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Buddy> Buddies { get; set; }
    public DbSet<Subject> Subjects { get; set; }
    public DbSet<HomeWork> HomeWorks { get; set; }
    public DbSet<HomeWorkFiles> HomeWorkFiles { get; set; }
    public DbSet<Choice> Choices { get; set; }
    public DbSet<HomeWorkHistory> HomeWorkHistories { get; set; }
    public DbSet<HomeWorkHistoryFile> HomeWorkHistoryFiles { get; set; }
    public DbSet<Notification> Notifications { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
