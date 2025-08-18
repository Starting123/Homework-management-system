
using System.Globalization;
using CsvHelper.Configuration.Attributes;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Outlier.Application.Entities;
using Outlier.Application.Infrastructure;

namespace Outlier.Application.Features.Csv;

public partial class CsvController
{
    [HttpGet]
    public async ValueTask<IActionResult> GetLuckyDrawnAsync(
        CancellationToken cancellationToken = default)
    {
        var handler = new GetLuckyDrawnHandler(_dbContext);
        var result = await handler.Handle(new GetLuckyDrawnQuery(), cancellationToken);

        return result switch
        {
            GetLuckyDrawnResult.Success success => GenerateCsvFile(success.Data),
            GetLuckyDrawnResult.NotFound notFound => new BadRequestObjectResult(notFound.Message),
            _ => throw new NotSupportedException(),
        };
    }

    private IActionResult GenerateCsvFile(List<GetLuckyDrawnRes> data)
    {
        var memoryStream = new MemoryStream();
        var streamWriter = new StreamWriter(memoryStream, leaveOpen: true);
        var csvWriter = new CsvHelper.CsvWriter(streamWriter, CultureInfo.InvariantCulture, leaveOpen: true);

        csvWriter.WriteHeader<GetLuckyDrawnRes>();

        csvWriter.NextRecord();

        foreach (var record in data)
        {
            csvWriter.WriteRecord(record);
            csvWriter.NextRecord();
        }

        streamWriter.Flush();
        memoryStream.Position = 0;

        return new FileStreamResult(memoryStream, "text/csv")
        {
            FileDownloadName = "LuckyDrawn.csv"
        };
    }

}

public record GetLuckyDrawnQuery() : IRequest<GetLuckyDrawnResult>;

public record GetLuckyDrawnRes(
    [property: CsvHelper.Configuration.Attributes.Name("UserId")]
    Guid UserId);

public record GetLuckyDrawnResult
{
    public record Success(List<GetLuckyDrawnRes> Data) : GetLuckyDrawnResult;
    public record NotFound(string Message) : GetLuckyDrawnResult;
}

public sealed class GetLuckyDrawnHandler(OutlierDbContext dbContext) : IRequestHandler<GetLuckyDrawnQuery, GetLuckyDrawnResult>
{
    public async Task<GetLuckyDrawnResult> Handle(GetLuckyDrawnQuery request, CancellationToken cancellationToken)
    {
        var eligibleUsers = await dbContext.User
            .Include(x => x.Winner)
            .Where(x => x.Points > 0 && x.Active && (x.Winner == null))
            .AsNoTracking()
            .Select(x => x.Id)
            .Distinct()
            .ToListAsync(cancellationToken);

        if (!eligibleUsers.Any())
        {
            return new GetLuckyDrawnResult.NotFound("No user have point > 0");
        }

        var data = eligibleUsers.Select(id => new GetLuckyDrawnRes(UserId: id.Value)).ToList();

        return new GetLuckyDrawnResult.Success(data);
    }
}
