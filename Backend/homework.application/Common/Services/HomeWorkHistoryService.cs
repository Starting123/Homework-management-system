using homework.application.Entities;
using homework.application.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace homework.application.Common.Services;

public class HomeWorkHistoryService
{
    private readonly ApplicationDbContext _dbContext;

    public HomeWorkHistoryService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>
    /// Get or create homework history for a user
    /// </summary>
    public async Task<HomeWorkHistory> GetOrCreateHistoryAsync(Guid homeWorkId, Guid userId)
    {
        var history = await _dbContext.HomeWorkHistories
            .Include(h => h.HistoryFiles)
            .Include(h => h.SelectedChoice)
            .FirstOrDefaultAsync(h => h.HomeWorkId == homeWorkId && h.UserId == userId && h.IsActive);

        if (history == null)
        {
            history = new HomeWorkHistory
            {
                HomeWorkId = homeWorkId,
                UserId = userId
            };
            _dbContext.HomeWorkHistories.Add(history);
            await _dbContext.SaveChangesAsync();
        }

        return history;
    }

    /// <summary>
    /// Submit an answer for homework
    /// </summary>
    public async Task<bool> SubmitAnswerAsync(Guid homeWorkId, Guid userId, string answer)
    {
        var history = await GetOrCreateHistoryAsync(homeWorkId, userId);
        history.SubmitAnswer(answer);
        await _dbContext.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Submit a choice selection for homework
    /// </summary>
    public async Task<bool> SubmitChoiceAsync(Guid homeWorkId, Guid userId, Guid choiceId)
    {
        var history = await GetOrCreateHistoryAsync(homeWorkId, userId);
        history.SubmitChoice(choiceId);
        await _dbContext.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Submit a file for homework
    /// </summary>
    public async Task<bool> SubmitFileAsync(Guid homeWorkId, Guid userId, string fileName, string fileType, long fileSize, FileCategory category, string filePath)
    {
        var history = await GetOrCreateHistoryAsync(homeWorkId, userId);
        
        var historyFile = new HomeWorkHistoryFile(fileName, fileType, fileSize, category, filePath)
        {
            HomeWorkHistoryId = history.Id
        };
        
        history.AddFile(historyFile);
        await _dbContext.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Get homework history for a user
    /// </summary>
    public async Task<HomeWorkHistory?> GetHistoryAsync(Guid homeWorkId, Guid userId)
    {
        return await _dbContext.HomeWorkHistories
            .Include(h => h.HistoryFiles)
            .Include(h => h.SelectedChoice)
            .Include(h => h.HomeWork)
            .Include(h => h.User)
            .FirstOrDefaultAsync(h => h.HomeWorkId == homeWorkId && h.UserId == userId && h.IsActive);
    }

    /// <summary>
    /// Get all homework histories for a user
    /// </summary>
    public async Task<List<HomeWorkHistory>> GetUserHistoriesAsync(Guid userId)
    {
        return await _dbContext.HomeWorkHistories
            .Include(h => h.HistoryFiles)
            .Include(h => h.SelectedChoice)
            .Include(h => h.HomeWork)
            .Where(h => h.UserId == userId && h.IsActive)
            .OrderByDescending(h => h.CreatedAt)
            .ToListAsync();
    }

    /// <summary>
    /// Get all submissions for a specific homework
    /// </summary>
    public async Task<List<HomeWorkHistory>> GetHomeworkSubmissionsAsync(Guid homeWorkId)
    {
        return await _dbContext.HomeWorkHistories
            .Include(h => h.HistoryFiles)
            .Include(h => h.SelectedChoice)
            .Include(h => h.User)
            .Where(h => h.HomeWorkId == homeWorkId && h.IsActive)
            .OrderBy(h => h.CreatedAt)
            .ToListAsync();
    }

    /// <summary>
    /// Get files by category for a homework history
    /// </summary>
    public async Task<List<HomeWorkHistoryFile>> GetFilesByCategoryAsync(Guid homeWorkHistoryId, FileCategory category)
    {
        return await _dbContext.HomeWorkHistoryFiles
            .Where(f => f.HomeWorkHistoryId == homeWorkHistoryId && f.Category == category && f.IsActive)
            .OrderBy(f => f.CreatedAt)
            .ToListAsync();
    }

    /// <summary>
    /// Check if user has submitted homework
    /// </summary>
    public async Task<bool> HasUserSubmittedAsync(Guid homeWorkId, Guid userId)
    {
        var history = await _dbContext.HomeWorkHistories
            .FirstOrDefaultAsync(h => h.HomeWorkId == homeWorkId && h.UserId == userId && h.IsActive);
        
        return history?.Status == HomeWorkSubmissionStatus.Submitted;
    }

    /// <summary>
    /// Get submission statistics for a homework
    /// </summary>
    public async Task<HomeworkSubmissionStats> GetSubmissionStatsAsync(Guid homeWorkId)
    {
        var submissions = await _dbContext.HomeWorkHistories
            .Where(h => h.HomeWorkId == homeWorkId && h.IsActive)
            .ToListAsync();

        return new HomeworkSubmissionStats
        {
            TotalSubmissions = submissions.Count,
            SubmittedCount = submissions.Count(s => s.Status == HomeWorkSubmissionStatus.Submitted),
            InProgressCount = submissions.Count(s => s.Status == HomeWorkSubmissionStatus.InProgress),
            HasAnswerCount = submissions.Count(s => !string.IsNullOrEmpty(s.Answer)),
            HasChoiceCount = submissions.Count(s => s.SelectedChoiceId.HasValue),
            HasFilesCount = submissions.Count(s => s.HistoryFiles?.Any() == true)
        };
    }
}

public class HomeworkSubmissionStats
{
    public int TotalSubmissions { get; set; }
    public int SubmittedCount { get; set; }
    public int InProgressCount { get; set; }
    public int HasAnswerCount { get; set; }
    public int HasChoiceCount { get; set; }
    public int HasFilesCount { get; set; }
}
