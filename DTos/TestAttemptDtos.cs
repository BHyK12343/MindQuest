namespace MindQuest.DTOs;

public class SubmitAttemptRequest
{
    public List<AnswerDto> Answers { get; set; } = new();
}

public class AnswerDto
{
    public int QuestionId { get; set; }
    public int OptionId { get; set; }
}

public class AttemptResultDto
{
    public int AttemptId { get; set; }
    public int TestId { get; set; }
    public string TestTitle { get; set; } = string.Empty;
    public int TotalScore { get; set; }
    public int MaxScore { get; set; }
    public string? InterpretationTitle { get; set; }
    public string? InterpretationDescription { get; set; }
    public string? InterpretationRecommendation { get; set; }
    public DateTime CompletedAt { get; set; }
}

public class AttemptHistoryItemDto
{
    public int AttemptId { get; set; }
    public int TestId { get; set; }
    public string TestTitle { get; set; } = string.Empty;
    public int TotalScore { get; set; }
    public int MaxScore { get; set; }
    public string? InterpretationTitle { get; set; }
    public DateTime CompletedAt { get; set; }
}