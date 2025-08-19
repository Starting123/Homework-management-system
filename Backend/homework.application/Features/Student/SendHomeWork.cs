using homework.application.Common.Services;
using homework.application.Entities;
using homework.application.Infrastructure;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace homework.application.Features.Student;

public partial class StudentController : ApiControllerBase<StudentController>
{
    [HttpPost("send-homework")]
    public async Task<IActionResult> SendHomeWork([FromBody] SendHomeWorkRequest request)
    {
        var command = new SendHomeWorkCommand(
            request.HomeWorkId,
            request.UserId,
            request.Answer,
            request.SelectedChoiceId,
            request.Files
        );
        
        var result = await Mediator.Send(command);
        return result.Match(
            success => Ok(success),
            error => BadRequest(error)
        );
    }
}

public record SendHomeWorkRequest(
    Guid HomeWorkId,
    Guid UserId,
    string? Answer,
    Guid? SelectedChoiceId,
    List<FileSubmissionRequest>? Files
);

public record FileSubmissionRequest(
    string FileName,
    string FileType,
    long FileSize,
    FileCategory Category,
    string FilePath
);

public record SendHomeWorkCommand(
    Guid HomeWorkId,
    Guid UserId,
    string? Answer,
    Guid? SelectedChoiceId,
    List<FileSubmissionRequest>? Files
) : IRequest<SendHomeWorkResult>;

public abstract record SendHomeWorkResult
{
    public sealed record Success(SendHomeWorkResponse Response) : SendHomeWorkResult;
    public sealed record HomeWorkNotFound : SendHomeWorkResult;
    public sealed record UserNotFound : SendHomeWorkResult;
    public sealed record ChoiceNotFound : SendHomeWorkResult;
    public sealed record InvalidFileType : SendHomeWorkResult;
    public sealed record ValidationError(string Message) : SendHomeWorkResult;
}

public record SendHomeWorkResponse(
    Guid HomeWorkHistoryId,
    string? Answer,
    Guid? SelectedChoiceId,
    List<FileSubmissionResponse> Files,
    HomeWorkSubmissionStatus Status,
    DateTime SubmittedAt
);

public record FileSubmissionResponse(
    Guid FileId,
    string FileName,
    string FileType,
    long FileSize,
    FileCategory Category,
    string FilePath
);

internal sealed class SendHomeWorkCommandHandler : IRequestHandler<SendHomeWorkCommand, SendHomeWorkResult>
{
    private readonly ApplicationDbContext _dbContext;
    private readonly HomeWorkHistoryService _historyService;

    public SendHomeWorkCommandHandler(ApplicationDbContext dbContext, HomeWorkHistoryService historyService)
    {
        _dbContext = dbContext;
        _historyService = historyService;
    }

    public async Task<SendHomeWorkResult> Handle(SendHomeWorkCommand request, CancellationToken cancellationToken)
    {
        // Validate HomeWork exists and is active
        var homeWork = await _dbContext.HomeWorks
            .Include(h => h.Choices)
            .FirstOrDefaultAsync(h => h.Id == request.HomeWorkId && h.IsActive, cancellationToken);
        
        if (homeWork == null)
            return new SendHomeWorkResult.HomeWorkNotFound();

        // Validate User exists and is active
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Id == request.UserId && u.IsActive, cancellationToken);
        
        if (user == null)
            return new SendHomeWorkResult.UserNotFound();

        // Validate Choice if provided
        if (request.SelectedChoiceId.HasValue)
        {
            var choice = homeWork.Choices?.FirstOrDefault(c => c.Id == request.SelectedChoiceId.Value && c.IsActive);
            if (choice == null)
                return new SendHomeWorkResult.ChoiceNotFound();
        }

        // Validate files if provided
        if (request.Files?.Any() == true)
        {
            foreach (var file in request.Files)
            {
                if (!IsValidFileType(file.FileType, file.Category))
                    return new SendHomeWorkResult.InvalidFileType();
            }
        }

        try
        {
            // Get or create homework history
            var history = await _historyService.GetOrCreateHistoryAsync(request.HomeWorkId, request.UserId);

            // Submit answer if provided
            if (!string.IsNullOrEmpty(request.Answer))
            {
                history.SubmitAnswer(request.Answer);
            }

            // Submit choice if provided
            if (request.SelectedChoiceId.HasValue)
            {
                history.SubmitChoice(request.SelectedChoiceId.Value);
            }

            // Submit files if provided
            var submittedFiles = new List<FileSubmissionResponse>();
            if (request.Files?.Any() == true)
            {
                foreach (var fileRequest in request.Files)
                {
                    var historyFile = new HomeWorkHistoryFile(
                        fileRequest.FileName,
                        fileRequest.FileType,
                        fileRequest.FileSize,
                        fileRequest.Category,
                        fileRequest.FilePath
                    )
                    {
                        HomeWorkHistoryId = history.Id
                    };

                    history.AddFile(historyFile);
                    submittedFiles.Add(new FileSubmissionResponse(
                        historyFile.Id,
                        historyFile.FileName,
                        historyFile.FileType,
                        historyFile.FileSize,
                        historyFile.Category,
                        historyFile.FilePath
                    ));
                }
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            var response = new SendHomeWorkResponse(
                history.Id,
                history.Answer,
                history.SelectedChoiceId,
                submittedFiles,
                history.Status,
                history.UpdatedAt ?? history.CreatedAt
            );

            return new SendHomeWorkResult.Success(response);
        }
        catch (Exception ex)
        {
            return new SendHomeWorkResult.ValidationError($"เกิดข้อผิดพลาดในการบันทึกข้อมูล: {ex.Message}");
        }
    }

    private static bool IsValidFileType(string fileType, FileCategory category)
    {
        return category switch
        {
            FileCategory.Image => fileType.StartsWith("image/"),
            FileCategory.Audio => fileType.StartsWith("audio/"),
            FileCategory.Video => fileType.StartsWith("video/"),
            FileCategory.Document => fileType.StartsWith("application/") || fileType.StartsWith("text/"),
            FileCategory.Other => true,
            _ => false
        };
    }
}
