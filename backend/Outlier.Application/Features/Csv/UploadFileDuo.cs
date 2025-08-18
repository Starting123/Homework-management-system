using System.Globalization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Outlier.Application.Infrastructure;
using CsvHelper;
using Microsoft.EntityFrameworkCore;
using CsvHelper.Configuration;
using Outlier.Application.Entities;

namespace Outlier.Application.Features.Csv;

public partial class CsvController

{
    [HttpPost("duo")]
    public async Task<IActionResult> UploadLuckyDuoDrawnAsync(IFormFile file, CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
            return new BadRequestObjectResult("File is empty");

        List<UploadLuckyDrawnReq> records;
        try
        {
            using var stream = file.OpenReadStream();
            using var reader = new StreamReader(stream);
            using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                PrepareHeaderForMatch = args => args.Header.Trim().ToLower(),
            });

            records = csv.GetRecords<UploadLuckyDrawnReq>().ToList();
        }
        catch (Exception ex)
        {
            return new BadRequestObjectResult($"Invalid CSV format: {ex.Message}");
        }

        if (!records.Any())
            return new BadRequestObjectResult("No data in file");


        var customerIdsFromCsv = records
            .Select(r => r.UserId)
            .Where(id => id != Guid.Empty)
            .Distinct()
            .ToList();

        if (!customerIdsFromCsv.Any())
            return new BadRequestObjectResult("No valid CustomerId found in file.");

        var userIds = customerIdsFromCsv.Select(g => Entities.UserId.From(g)).ToList();

        var winnerGroup = await _dbContext.Winner
            .Where(w => w.TypeWinner == "Group" && userIds.Contains(w.UserId))
            .Select(w => w.UserId)
            .AnyAsync(cancellationToken);

        if (winnerGroup)
        {
            return new BadRequestObjectResult("ไม่สามารถเอา ไอดีของผู้ชนะรางว้ลแบบกลุ่มมาได้");
        }

        var existingCustomerIds = await _dbContext.User
            .Where(c => userIds.Contains(c.Id))
            .Select(c => c.Id)
            .ToListAsync(cancellationToken);

        if (!existingCustomerIds.Any())
        {
            return new BadRequestObjectResult("No valid CustomerId found in the database.");
        }

        var alreadyDrawnIds = await _dbContext.Winner
            .Where(w => existingCustomerIds.Contains(w.UserId))
            .Select(w => w.UserId)
            .ToListAsync(cancellationToken);

        var newValidIds = existingCustomerIds.Except(alreadyDrawnIds).ToList();


        foreach (var id in newValidIds)
        {
            var winner = new M_Winner(id, "Duo");
            _dbContext.Winner.Add(winner);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new OkObjectResult($"Uploaded {newValidIds.Count} new records. Invalid or duplicate CustomerIds were skipped.");
    }
}
