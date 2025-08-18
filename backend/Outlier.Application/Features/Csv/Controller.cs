using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Outlier.Application.Common.Constants;
using Outlier.Application.Infrastructure;

namespace Outlier.Application.Features.Csv;

[ApiController]
[Authorize(AuthenticationSchemes = AuthenticationSchemes.Admin)]
[Route("api/csv")]
public partial class CsvController : ControllerBase
{
    private readonly OutlierDbContext _dbContext;

    public CsvController(OutlierDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }
}
