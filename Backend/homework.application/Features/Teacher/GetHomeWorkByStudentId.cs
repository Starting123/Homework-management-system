using homework.application.Common.Services;
using homework.application.Entities;
using homework.application.Infrastructure;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace homework.application.Features.Teacher;

public partial class TeacherController : ApiControllerBase<TeacherController>
{
    [HttpGet("homework-submissions/{homeWorkId}")]
    public async Task<IActionResult> GetHomeWorkSubmissions(Guid homeWorkId)
    {
        var query = new GetHomeWorkSubmissionsQuery(homeWorkId);
        var result = await Mediator.Send(query);
        return result.Match(
            success => Ok(success),
            notFound => NotFound(notFound),
            unauthorized => Unauthorized(unauthorized)
        );
    }

    [HttpGet("student-homework/{studentId}")]
    public async Task<IActionResult> GetStudentHomeWorkHistory(Guid studentId)
    {
        var query = new GetStudentHomeWorkHistoryQuery(studentId);
        var result = await Mediator.Send(query);
        return result.Match(
            success => Ok(success),
            notFound => NotFound(notFound),
            unauthorized => Unauthorized(unauthorized)
        );
    }

    [HttpGet("homework-detail/{homeWorkId}/{studentId}")]
    public async Task<IActionResult> GetHomeWorkDetail(Guid homeWorkId, Guid studentId)
    {
        var query = new GetHomeWorkDetailQuery(homeWorkId, studentId);
        var result = await Mediator.Send(query);
        return result.Match(
            success => Ok(success),
            notFound => NotFound(notFound),
            unauthorized => Unauthorized(unauthorized)
        );
    }

    [HttpGet("homework-statistics/{homeWorkId}")]
    public async Task<IActionResult> GetHomeWorkStatistics(Guid homeWorkId)
    {
        var query = new GetHomeWorkStatisticsQuery(homeWorkId);
        var result = await Mediator.Send(query);
        return result.Match(
            success => Ok(success),
            notFound => NotFound(notFound),
            unauthorized => Unauthorized(unauthorized)
        );
    }

    [HttpGet("students-by-subject/{subjectId}")]
    public async Task<IActionResult> GetStudentsBySubject(Guid subjectId)
    {
        var query = new GetStudentsBySubjectQuery(subjectId);
        var result = await Mediator.Send(query);
        return result.Match(
            success => Ok(success),
            notFound => NotFound(notFound),
            unauthorized => Unauthorized(unauthorized)
        );
    }
}

public record GetHomeWorkSubmissionsQuery(Guid HomeWorkId) : IRequest<GetHomeWorkSubmissionsResult>;
public record GetStudentHomeWorkHistoryQuery(Guid StudentId) : IRequest<GetStudentHomeWorkHistoryResult>;
public record GetHomeWorkDetailQuery(Guid HomeWorkId, Guid StudentId) : IRequest<GetHomeWorkDetailResult>;
public record GetHomeWorkStatisticsQuery(Guid HomeWorkId) : IRequest<GetHomeWorkStatisticsResult>;
public record GetStudentsBySubjectQuery(Guid SubjectId) : IRequest<GetStudentsBySubjectResult>;

public abstract record GetHomeWorkSubmissionsResult
{
    public sealed record Success(List<StudentSubmissionResponse> Submissions) : GetHomeWorkSubmissionsResult;
    public sealed record NotFound : GetHomeWorkSubmissionsResult;
    public sealed record Unauthorized : GetHomeWorkSubmissionsResult;
}

public abstract record GetStudentHomeWorkHistoryResult
{
    public sealed record Success(List<StudentSubmissionResponse> Submissions) : GetStudentHomeWorkHistoryResult;
    public sealed record NotFound : GetStudentHomeWorkHistoryResult;
    public sealed record Unauthorized : GetStudentHomeWorkHistoryResult;
}

public abstract record GetHomeWorkDetailResult
{
    public sealed record Success(StudentSubmissionDetailResponse Submission) : GetHomeWorkDetailResult;
    public sealed record NotFound : GetHomeWorkDetailResult;
    public sealed record Unauthorized : GetHomeWorkDetailResult;
}

public abstract record GetHomeWorkStatisticsResult
{
    public sealed record Success(HomeWorkStatisticsResponse Statistics) : GetHomeWorkStatisticsResult;
    public sealed record NotFound : GetHomeWorkStatisticsResult;
    public sealed record Unauthorized : GetHomeWorkStatisticsResult;
}

public abstract record GetStudentsBySubjectResult
{
    public sealed record Success(List<StudentInfoResponse> Students) : GetStudentsBySubjectResult;
    public sealed record NotFound : GetStudentsBySubjectResult;
    public sealed record Unauthorized : GetStudentsBySubjectResult;
}

public record StudentSubmissionResponse(
    Guid Id,
    Guid HomeWorkId,
    Guid StudentId,
    string StudentName,
    string? Answer,
    DateTime? AnswerSubmittedAt,
    Guid? SelectedChoiceId,
    string? SelectedChoiceName,
    DateTime? ChoiceSubmittedAt,
    List<FileSubmissionResponse> Files,
    HomeWorkSubmissionStatus Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public record StudentSubmissionDetailResponse(
    Guid Id,
    Guid HomeWorkId,
    Guid StudentId,
    StudentInfoResponse Student,
    HomeWorkInfoResponse HomeWork,
    string? Answer,
    DateTime? AnswerSubmittedAt,
    ChoiceInfoResponse? SelectedChoice,
    DateTime? ChoiceSubmittedAt,
    List<FileSubmissionResponse> Files,
    HomeWorkSubmissionStatus Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public record StudentInfoResponse(
    Guid Id,
    string? FirstName,
    string? LastName,
    string? LineUserId,
    string? Code
);

public record HomeWorkInfoResponse(
    Guid Id,
    string Name,
    string Description,
    int Seq,
    string SubjectName
);

public record ChoiceInfoResponse(
    Guid Id,
    string Name,
    int Sequence,
    bool IsCorrect
);

public record FileSubmissionResponse(
    Guid Id,
    string FileName,
    string? FileType,
    long FileSize,
    FileCategory Category,
    string FilePath,
    DateTime CreatedAt
);

public record HomeWorkStatisticsResponse(
    int TotalStudents,
    int SubmittedCount,
    int InProgressCount,
    int HasAnswerCount,
    int HasChoiceCount,
    int HasFilesCount,
    List<SubmissionTypeBreakdown> Breakdown
);

public record SubmissionTypeBreakdown(
    string Type,
    int Count,
    double Percentage
);

internal sealed class GetHomeWorkSubmissionsQueryHandler : IRequestHandler<GetHomeWorkSubmissionsQuery, GetHomeWorkSubmissionsResult>
{
    private readonly ApplicationDbContext _dbContext;
    private readonly HomeWorkHistoryService _historyService;

    public GetHomeWorkSubmissionsQueryHandler(ApplicationDbContext dbContext, HomeWorkHistoryService historyService)
    {
        _dbContext = dbContext;
        _historyService = historyService;
    }

    public async Task<GetHomeWorkSubmissionsResult> Handle(GetHomeWorkSubmissionsQuery request, CancellationToken cancellationToken)
    {
        // Check if homework exists
        var homeWork = await _dbContext.HomeWorks
            .Include(h => h.Subject)
            .FirstOrDefaultAsync(h => h.Id == request.HomeWorkId && h.IsActive, cancellationToken);
        
        if (homeWork == null)
            return new GetHomeWorkSubmissionsResult.NotFound();

        var submissions = await _historyService.GetHomeworkSubmissionsAsync(request.HomeWorkId);
        
        if (!submissions.Any())
            return new GetHomeWorkSubmissionsResult.NotFound();

        var responses = submissions.Select(s => MapToStudentSubmissionResponse(s, homeWork)).ToList();
        return new GetHomeWorkSubmissionsResult.Success(responses);
    }

    private static StudentSubmissionResponse MapToStudentSubmissionResponse(HomeWorkHistory history, HomeWork homeWork)
    {
        return new StudentSubmissionResponse(
            history.Id,
            history.HomeWorkId,
            history.UserId,
            $"{history.User?.FirstName} {history.User?.LastName}".Trim(),
            history.Answer,
            history.AnswerSubmittedAt,
            history.SelectedChoiceId,
            history.SelectedChoice?.Name,
            history.ChoiceSubmittedAt,
            history.HistoryFiles?.Select(f => new FileSubmissionResponse(
                f.Id,
                f.FileName,
                f.FileType,
                f.FileSize,
                f.Category,
                f.FilePath,
                f.CreatedAt
            )).ToList() ?? new List<FileSubmissionResponse>(),
            history.Status,
            history.CreatedAt,
            history.UpdatedAt
        );
    }
}

internal sealed class GetStudentHomeWorkHistoryQueryHandler : IRequestHandler<GetStudentHomeWorkHistoryQuery, GetStudentHomeWorkHistoryResult>
{
    private readonly ApplicationDbContext _dbContext;
    private readonly HomeWorkHistoryService _historyService;

    public GetStudentHomeWorkHistoryQueryHandler(ApplicationDbContext dbContext, HomeWorkHistoryService historyService)
    {
        _dbContext = dbContext;
        _historyService = historyService;
    }

    public async Task<GetStudentHomeWorkHistoryResult> Handle(GetStudentHomeWorkHistoryQuery request, CancellationToken cancellationToken)
    {
        // Check if student exists
        var student = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Id == request.StudentId && u.IsActive, cancellationToken);
        
        if (student == null)
            return new GetStudentHomeWorkHistoryResult.NotFound();

        var histories = await _historyService.GetUserHistoriesAsync(request.StudentId);
        
        if (!histories.Any())
            return new GetStudentHomeWorkHistoryResult.NotFound();

        var responses = histories.Select(MapToStudentSubmissionResponse).ToList();
        return new GetStudentHomeWorkHistoryResult.Success(responses);
    }

    private static StudentSubmissionResponse MapToStudentSubmissionResponse(HomeWorkHistory history)
    {
        return new StudentSubmissionResponse(
            history.Id,
            history.HomeWorkId,
            history.UserId,
            $"{history.User?.FirstName} {history.User?.LastName}".Trim(),
            history.Answer,
            history.AnswerSubmittedAt,
            history.SelectedChoiceId,
            history.SelectedChoice?.Name,
            history.ChoiceSubmittedAt,
            history.HistoryFiles?.Select(f => new FileSubmissionResponse(
                f.Id,
                f.FileName,
                f.FileType,
                f.FileSize,
                f.Category,
                f.FilePath,
                f.CreatedAt
            )).ToList() ?? new List<FileSubmissionResponse>(),
            history.Status,
            history.CreatedAt,
            history.UpdatedAt
        );
    }
}

internal sealed class GetHomeWorkDetailQueryHandler : IRequestHandler<GetHomeWorkDetailQuery, GetHomeWorkDetailResult>
{
    private readonly ApplicationDbContext _dbContext;
    private readonly HomeWorkHistoryService _historyService;

    public GetHomeWorkDetailQueryHandler(ApplicationDbContext dbContext, HomeWorkHistoryService historyService)
    {
        _dbContext = dbContext;
        _historyService = historyService;
    }

    public async Task<GetHomeWorkDetailResult> Handle(GetHomeWorkDetailQuery request, CancellationToken cancellationToken)
    {
        // Check if homework exists
        var homeWork = await _dbContext.HomeWorks
            .Include(h => h.Subject)
            .FirstOrDefaultAsync(h => h.Id == request.HomeWorkId && h.IsActive, cancellationToken);
        
        if (homeWork == null)
            return new GetHomeWorkDetailResult.NotFound();

        // Check if student exists
        var student = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Id == request.StudentId && u.IsActive, cancellationToken);
        
        if (student == null)
            return new GetHomeWorkDetailResult.NotFound();

        var history = await _historyService.GetHistoryAsync(request.HomeWorkId, request.StudentId);
        
        if (history == null)
            return new GetHomeWorkDetailResult.NotFound();

        var response = MapToStudentSubmissionDetailResponse(history, homeWork, student);
        return new GetHomeWorkDetailResult.Success(response);
    }

    private static StudentSubmissionDetailResponse MapToStudentSubmissionDetailResponse(HomeWorkHistory history, HomeWork homeWork, User student)
    {
        return new StudentSubmissionDetailResponse(
            history.Id,
            history.HomeWorkId,
            history.UserId,
            new StudentInfoResponse(
                student.Id,
                student.FirstName,
                student.LastName,
                student.LineUserId,
                student.Code
            ),
            new HomeWorkInfoResponse(
                homeWork.Id,
                homeWork.Name,
                homeWork.Description,
                homeWork.Seq,
                homeWork.Subject?.Name ?? "Unknown"
            ),
            history.Answer,
            history.AnswerSubmittedAt,
            history.SelectedChoice != null ? new ChoiceInfoResponse(
                history.SelectedChoice.Id,
                history.SelectedChoice.Name,
                history.SelectedChoice.Sequence,
                history.SelectedChoice.IsCorrect
            ) : null,
            history.ChoiceSubmittedAt,
            history.HistoryFiles?.Select(f => new FileSubmissionResponse(
                f.Id,
                f.FileName,
                f.FileType,
                f.FileSize,
                f.Category,
                f.FilePath,
                f.CreatedAt
            )).ToList() ?? new List<FileSubmissionResponse>(),
            history.Status,
            history.CreatedAt,
            history.UpdatedAt
        );
    }
}

internal sealed class GetHomeWorkStatisticsQueryHandler : IRequestHandler<GetHomeWorkStatisticsQuery, GetHomeWorkStatisticsResult>
{
    private readonly ApplicationDbContext _dbContext;
    private readonly HomeWorkHistoryService _historyService;

    public GetHomeWorkStatisticsQueryHandler(ApplicationDbContext dbContext, HomeWorkHistoryService historyService)
    {
        _dbContext = dbContext;
        _historyService = historyService;
    }

    public async Task<GetHomeWorkStatisticsResult> Handle(GetHomeWorkStatisticsQuery request, CancellationToken cancellationToken)
    {
        // Check if homework exists
        var homeWork = await _dbContext.HomeWorks
            .FirstOrDefaultAsync(h => h.Id == request.HomeWorkId && h.IsActive, cancellationToken);
        
        if (homeWork == null)
            return new GetHomeWorkStatisticsResult.NotFound();

        var stats = await _historyService.GetSubmissionStatsAsync(request.HomeWorkId);
        
        // Calculate breakdown
        var breakdown = new List<SubmissionTypeBreakdown>();
        if (stats.TotalSubmissions > 0)
        {
            breakdown.Add(new SubmissionTypeBreakdown("Submitted", stats.SubmittedCount, (double)stats.SubmittedCount / stats.TotalSubmissions * 100));
            breakdown.Add(new SubmissionTypeBreakdown("In Progress", stats.InProgressCount, (double)stats.InProgressCount / stats.TotalSubmissions * 100));
            breakdown.Add(new SubmissionTypeBreakdown("Has Answer", stats.HasAnswerCount, (double)stats.HasAnswerCount / stats.TotalSubmissions * 100));
            breakdown.Add(new SubmissionTypeBreakdown("Has Choice", stats.HasChoiceCount, (double)stats.HasChoiceCount / stats.TotalSubmissions * 100));
            breakdown.Add(new SubmissionTypeBreakdown("Has Files", stats.HasFilesCount, (double)stats.HasFilesCount / stats.TotalSubmissions * 100));
        }

        var response = new HomeWorkStatisticsResponse(
            stats.TotalSubmissions,
            stats.SubmittedCount,
            stats.InProgressCount,
            stats.HasAnswerCount,
            stats.HasChoiceCount,
            stats.HasFilesCount,
            breakdown
        );

        return new GetHomeWorkStatisticsResult.Success(response);
    }
}

internal sealed class GetStudentsBySubjectQueryHandler : IRequestHandler<GetStudentsBySubjectQuery, GetStudentsBySubjectResult>
{
    private readonly ApplicationDbContext _dbContext;

    public GetStudentsBySubjectQueryHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<GetStudentsBySubjectResult> Handle(GetStudentsBySubjectQuery request, CancellationToken cancellationToken)
    {
        // Check if subject exists
        var subject = await _dbContext.Subjects
            .FirstOrDefaultAsync(s => s.Id == request.SubjectId && s.IsActive, cancellationToken);
        
        if (subject == null)
            return new GetStudentsBySubjectResult.NotFound();

        // Get students who have submitted homework for this subject
        var students = await _dbContext.HomeWorkHistories
            .Include(h => h.User)
            .Include(h => h.HomeWork)
            .Where(h => h.HomeWork.SubjectId == request.SubjectId && h.IsActive)
            .Select(h => h.User)
            .Distinct()
            .Where(u => u.IsActive)
            .OrderBy(u => u.FirstName)
            .ThenBy(u => u.LastName)
            .ToListAsync(cancellationToken);

        if (!students.Any())
            return new GetStudentsBySubjectResult.NotFound();

        var responses = students.Select(s => new StudentInfoResponse(
            s.Id,
            s.FirstName,
            s.LastName,
            s.LineUserId,
            s.Code
        )).ToList();

        return new GetStudentsBySubjectResult.Success(responses);
    }
}