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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
