using System.Security.Claims;
using Outlier.Application.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Outlier.Application.Common.Constants;
using LanguageExt.Pipes;

namespace Outlier.Application.Infrastructure;

public class OutlierDbContext : DbContext
{
    private readonly IHttpContextAccessor httpContextAccessor;

    public OutlierDbContext(
        IHttpContextAccessor httpContextAccessor,
        DbContextOptions<OutlierDbContext> options)
        : base(options)
    {
        this.httpContextAccessor = httpContextAccessor;
    }

    public DbSet<Error> Error { get; set; }

    public DbSet<LineMessage> LineMessage { get; set; }

    public DbSet<PageView> PageView { get; set; }

    public DbSet<State> State { get; set; }

    public DbSet<M_Round> Rounds { get; set; }

    public DbSet<Admin> Admin { get; set; }

    public DbSet<District> District { get; set; }

    public DbSet<Product> Product { get; set; }

    public DbSet<Province> Province { get; set; }

    public DbSet<Remark> Remark { get; set; }

    public DbSet<Store> Store { get; set; }

    public DbSet<SubDistrict> SubDistrict { get; set; }

    public DbSet<UOM> UOM { get; set; }

    public DbSet<User> User { get; set; }

    public DbSet<Receipt> Receipt { get; set; }

    public DbSet<ReceiptImage> ReceiptImage { get; set; }

    public DbSet<ReceiptProduct> ReceiptProduct { get; set; }

    public DbSet<M_Winner> Winner { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OutlierDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        this.CreateAuditInfo();
        this.UpdateAuditInfo();

        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override int SaveChanges()
    {
        this.CreateAuditInfo();
        this.UpdateAuditInfo();

        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        this.CreateAuditInfo();
        this.UpdateAuditInfo();

        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        this.CreateAuditInfo();
        this.UpdateAuditInfo();

        return base.SaveChangesAsync(cancellationToken);
    }

    private string GetActor()
    {
        var id = this.httpContextAccessor
                                 .HttpContext?
                                 .User
                                 .FindFirst(u => u.Type == ClaimTypes.NameIdentifier);

        if (id is not null)
        {
            return id.Value;
        }

        return AuditInfoConstant.DefaultCreatedBy;
    }

    private void CreateAuditInfo()
    {
        var addedEntities =
            this.ChangeTracker
                .Entries()
                .Where(e => e.Entity is IAuditInfo)
                .Where(e => e.State == EntityState.Added)
                .Select(e => e.Entity)
                .OfType<IAuditInfo>();

        addedEntities.Iter(entity =>
        {
            // สร้าง AuditInfo ใหม่เฉพาะเมื่อยังไม่มี
            if (entity.AuditInfo == null)
            {
                entity.AuditInfo = new AuditInfo(
                    this.GetActor(), DateTimeOffset.UtcNow);
            }
        });
    }

    private void UpdateAuditInfo()
    {
        var modifiedEntities =
            this.ChangeTracker
                .Entries()
                .Where(e => e.Entity is IAuditInfo)
                .Where(e => e.State == EntityState.Modified)
                .Select(e => e.Entity)
                .OfType<IAuditInfo>();

        modifiedEntities.Iter(entity =>
        {
            // ตรวจสอบว่า AuditInfo ไม่เป็น null ก่อน update
            if (entity.AuditInfo != null)
            {
                entity.AuditInfo.Update(
                    this.GetActor(), DateTimeOffset.UtcNow);
            }
            else
            {
                // สร้าง AuditInfo ใหม่ถ้าเป็น null
                entity.AuditInfo = new AuditInfo(
                    this.GetActor(), DateTimeOffset.UtcNow);
            }
        });
    }
}