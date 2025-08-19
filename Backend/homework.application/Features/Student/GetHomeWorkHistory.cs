using homework.application.Common.Services;
using homework.application.Entities;
using homework.application.Infrastructure;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace homework.application.Features.Student;

public partial class StudentController
{
    [HttpGet("homework-history/{homeWorkId}/{userId}")]
    public async Task<IActionResult> GetHomeWorkHistory(Guid homeWorkId, Guid userId)
    {
        var query = new GetHomeWorkHistoryQuery(homeWorkId, userId);
        var result = await Mediator.Send(query);
        return result.Match(
            success => Ok(success),
            notFound => NotFound(notFound)
        );
    }

    [HttpGet("user-homework-history/{userId}")]
    public async Task<IActionResult> GetUserHomeWorkHistory(Guid userId)
    {
        var query = new GetUserHomeWorkHistoryQuery(userId);
        var result = await Mediator.Send(query);
        return result.Match(
            success => Ok(success),
            notFound => NotFound(notFound)
        );
    }

    [HttpGet("homework-submissions/{homeWorkId}")]
    public async Task<IActionResult> GetHomeWorkSubmissions(Guid homeWorkId)
    {
        var query = new GetHomeWorkSubmissionsQuery(homeWorkId);
        var result = await Mediator.Send(query);
        return result.Match(
            success => Ok(success),
            notFound => NotFound(notFound)
        );
    }

    [HttpGet("submission-stats/{homeWorkId}")]
    public async Task<IActionResult> GetSubmissionStats(Guid homeWorkId)
    {
        var query = new GetSubmissionStatsQuery(homeWorkId);
        var result = await Mediator.Send(query);
        return result.Match(
            success => Ok(success),
            notFound => NotFound(notFound)
        );
    }
}

public record GetHomeWorkHistoryQuery(Guid HomeWorkId, Guid UserId) : IRequest<GetHomeWorkHistoryResult>;
public record GetUserHomeWorkHistoryQuery(Guid UserId) : IRequest<GetUserHomeWorkHistoryResult>;
public record GetHomeWorkSubmissionsQuery(Guid HomeWorkId) : IRequest<GetHomeWorkSubmissionsResult>;
public record GetSubmissionStatsQuery(Guid HomeWorkId) : IRequest<GetSubmissionStatsResult>;

public abstract record GetHomeWorkHistoryResult
{
    public sealed record Success(HomeWorkHistoryResponse Response) : GetHomeWorkHistoryResult;
    public sealed record NotFound : GetHomeWorkHistoryResult;
}

public abstract record GetUserHomeWorkHistoryResult
{
    public sealed record Success(List<HomeWorkHistoryResponse> Responses) : GetUserHomeWorkHistoryResult;
    public sealed record NotFound : GetUserHomeWorkHistoryResult;
}

public abstract record GetHomeWorkSubmissionsResult
{
    public sealed record Success(List<HomeWorkHistoryResponse> Responses) : GetHomeWorkSubmissionsResult;
    public sealed record NotFound : GetHomeWorkSubmissionsResult;
}

public abstract record GetSubmissionStatsResult
{
    public sealed record Success(HomeworkSubmissionStats Stats) : GetSubmissionStatsResult;
    public sealed record NotFound : GetSubmissionStatsResult;
}

public record HomeWorkHistoryResponse(
    Guid Id,
    Guid HomeWorkId,
    Guid UserId,
    string? Answer,
    DateTime? AnswerSubmittedAt,
    Guid? SelectedChoiceId,
    DateTime? ChoiceSubmittedAt,
    List<HomeWorkHistoryFileResponse> Files,
    HomeWorkSubmissionStatus Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public record HomeWorkHistoryFileResponse(
    Guid Id,
    string FileName,
    string? FileType,
    long FileSize,
    FileCategory Category,
    string FilePath,
    DateTime CreatedAt
);

internal sealed class GetHomeWorkHistoryQueryHandler : IRequestHandler<GetHomeWorkHistoryQuery, GetHomeWorkHistoryResult>
{
    private readonly HomeWorkHistoryService _historyService;

    public GetHomeWorkHistoryQueryHandler(HomeWorkHistoryService historyService)
    {
        _historyService = historyService;
    }

    public async Task<GetHomeWorkHistoryResult> Handle(GetHomeWorkHistoryQuery request, CancellationToken cancellationToken)
    {
        var history = await _historyService.GetHistoryAsync(request.HomeWorkId, request.UserId);
        
        if (history == null)
            return new GetHomeWorkHistoryResult.NotFound();

        var response = MapToResponse(history);
        return new GetHomeWorkHistoryResult.Success(response);
    }

    private static HomeWorkHistoryResponse MapToResponse(HomeWorkHistory history)
    {
        return new HomeWorkHistoryResponse(
            history.Id,
            history.HomeWorkId,
            history.UserId,
            history.Answer,
            history.AnswerSubmittedAt,
            history.SelectedChoiceId,
            history.ChoiceSubmittedAt,
            history.HistoryFiles?.Select(f => new HomeWorkHistoryFileResponse(
                f.Id,
                f.FileName,
                f.FileType,
                f.FileSize,
                f.Category,
                f.FilePath,
                f.CreatedAt
            )).ToList() ?? new List<HomeWorkHistoryFileResponse>(),
            history.Status,
            history.CreatedAt,
            history.UpdatedAt
        );
    }
}

internal sealed class GetUserHomeWorkHistoryQueryHandler : IRequestHandler<GetUserHomeWorkHistoryQuery, GetUserHomeWorkHistoryResult>
{
    private readonly HomeWorkHistoryService _historyService;

    public GetUserHomeWorkHistoryQueryHandler(HomeWorkHistoryService historyService)
    {
        _historyService = historyService;
    }

    public async Task<GetUserHomeWorkHistoryResult> Handle(GetUserHomeWorkHistoryQuery request, CancellationToken cancellationToken)
    {
        var histories = await _historyService.GetUserHistoriesAsync(request.UserId);
        
        if (!histories.Any())
            return new GetUserHomeWorkHistoryResult.NotFound();

        var responses = histories.Select(MapToResponse).ToList();
        return new GetUserHomeWorkHistoryResult.Success(responses);
    }

    private static HomeWorkHistoryResponse MapToResponse(HomeWorkHistory history)
    {
        return new HomeWorkHistoryResponse(
            history.Id,
            history.HomeWorkId,
            history.UserId,
            history.Answer,
            history.AnswerSubmittedAt,
            history.SelectedChoiceId,
            history.ChoiceSubmittedAt,
            history.HistoryFiles?.Select(f => new HomeWorkHistoryFileResponse(
                f.Id,
                f.FileName,
                f.FileType,
                f.FileSize,
                f.Category,
                f.FilePath,
                f.CreatedAt
            )).ToList() ?? new List<HomeWorkHistoryFileResponse>(),
            history.Status,
            history.CreatedAt,
            history.UpdatedAt
        );
    }
}

internal sealed class GetHomeWorkSubmissionsQueryHandler : IRequestHandler<GetHomeWorkSubmissionsQuery, GetHomeWorkSubmissionsResult>
{
    private readonly HomeWorkHistoryService _historyService;

    public GetHomeWorkSubmissionsQueryHandler(HomeWorkHistoryService historyService)
    {
        _historyService = historyService;
    }

    public async Task<GetHomeWorkSubmissionsResult> Handle(GetHomeWorkSubmissionsQuery request, CancellationToken cancellationToken)
    {
        var submissions = await _historyService.GetHomeworkSubmissionsAsync(request.HomeWorkId);
        
        if (!submissions.Any())
            return new GetHomeWorkSubmissionsResult.NotFound();

        var responses = submissions.Select(MapToResponse).ToList();
        return new GetHomeWorkSubmissionsResult.Success(responses);
    }

    private static HomeWorkHistoryResponse MapToResponse(HomeWorkHistory history)
    {
        return new HomeWorkHistoryResponse(
            history.Id,
            history.HomeWorkId,
            history.UserId,
            history.Answer,
            history.AnswerSubmittedAt,
            history.SelectedChoiceId,
            history.ChoiceSubmittedAt,
            history.HistoryFiles?.Select(f => new HomeWorkHistoryFileResponse(
                f.Id,
                f.FileName,
                f.FileType,
                f.FileSize,
                f.Category,
                f.FilePath,
                f.CreatedAt
            )).ToList() ?? new List<HomeWorkHistoryFileResponse>(),
            history.Status,
            history.CreatedAt,
            history.UpdatedAt
        );
    }
}

internal sealed class GetSubmissionStatsQueryHandler : IRequestHandler<GetSubmissionStatsQuery, GetSubmissionStatsResult>
{
    private readonly HomeWorkHistoryService _historyService;
    private readonly ApplicationDbContext _dbContext;

    public GetSubmissionStatsQueryHandler(HomeWorkHistoryService historyService, ApplicationDbContext dbContext)
    {
        _historyService = historyService;
        _dbContext = dbContext;
    }

    public async Task<GetSubmissionStatsResult> Handle(GetSubmissionStatsQuery request, CancellationToken cancellationToken)
    {
        // Check if homework exists
        var homeWork = await _dbContext.HomeWorks
            .FirstOrDefaultAsync(h => h.Id == request.HomeWorkId && h.IsActive, cancellationToken);
        
        if (homeWork == null)
            return new GetSubmissionStatsResult.NotFound();

        var stats = await _historyService.GetSubmissionStatsAsync(request.HomeWorkId);
        return new GetSubmissionStatsResult.Success(stats);
    }
}
