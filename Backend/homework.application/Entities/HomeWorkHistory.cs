using System.ComponentModel.DataAnnotations;

namespace homework.application.Entities;

public class HomeWorkHistory
{
    public Guid Id { get; set; }
    public Guid HomeWorkId { get; set; }
    public Guid UserId { get; set; }
    
    public string? Answer { get; set; }
    public DateTime? AnswerSubmittedAt { get; set; }
    
            public Guid? SelectedChoiceId { get; set; }
    public DateTime? ChoiceSubmittedAt { get; set; }
    
    
    public HomeWorkSubmissionStatus Status { get; set; } = HomeWorkSubmissionStatus.InProgress;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public virtual HomeWork HomeWork { get; set; }
    public virtual User User { get; set; }
    public virtual Choice? SelectedChoice { get; set; }
    
    public HomeWorkHistory()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        IsActive = true;
    }
    
    public void SubmitAnswer(string answer)
    {
        Answer = answer;
        AnswerSubmittedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
        UpdateStatus();
    }
    
    public void SubmitChoice(Guid choiceId)
    {
        SelectedChoiceId = choiceId;
        ChoiceSubmittedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
        UpdateStatus();
    }
    
    public void AddFile(HomeWorkHistoryFile file)
    {
        HistoryFiles ??= new List<HomeWorkHistoryFile>();
        HistoryFiles.Add(file);
        UpdatedAt = DateTime.UtcNow;
        UpdateStatus();
    }
    
    private void UpdateStatus()
    {
        var hasAnswer = !string.IsNullOrEmpty(Answer);
        var hasChoice = SelectedChoiceId.HasValue;
        var hasFiles = HistoryFiles?.Any() == true;
        
        if (hasAnswer || hasChoice || hasFiles)
        {
            Status = HomeWorkSubmissionStatus.Submitted;
        }
        else
        {
            Status = HomeWorkSubmissionStatus.InProgress;
        }
    }
}

public enum HomeWorkSubmissionStatus
{
    InProgress = 0,
    Submitted = 1,
    Completed = 2
}

