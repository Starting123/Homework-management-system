using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Outlier.Application.Infrastructure;

public class OutlierDbContextDesignTime : IDesignTimeDbContextFactory<OutlierDbContext>
{
    public OutlierDbContext CreateDbContext(string[] args)
    {
        const string localConnectionString = "Server=localhost;Port=5432;Database=Omo2025;User Id=mac; Password=postgres";

        var builder = new DbContextOptionsBuilder<OutlierDbContext>();

        builder.UseNpgsql(localConnectionString);

        return new OutlierDbContext(
            default!,
            builder.Options);
    }
}