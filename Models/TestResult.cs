using Microsoft.AspNetCore.Identity;

namespace MindQuest.Models;

public class TestResult
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public IdentityUser? User { get; set; }

    public int TestId { get; set; }
    public Test? Test { get; set; }

    public string TestTitle { get; set; } = string.Empty;

    public int TotalScore { get; set; }
    public int MaxScore { get; set; }

    public string? InterpretationTitle { get; set; }
    public string? InterpretationDescription { get; set; }
    public string? InterpretationRecommendation { get; set; }

    // JSON: [{"questionId":1,"optionId":2,"score":1}]
    public string AnswersJson { get; set; } = "[]";

    public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
}