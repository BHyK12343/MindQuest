namespace MindQuest.Models;

public class Test
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    // Если 0 — при расчёте возьмём сумму максимумов вопросов
    public int MaxScore { get; set; }

    public List<Question> Questions { get; set; } = new();
    public List<Interpretation> Interpretations { get; set; } = new();
}

public class Question
{
    public int Id { get; set; }
    public int TestId { get; set; }
    public Test Test { get; set; } = null!;

    public string Text { get; set; } = string.Empty;
    public int Order { get; set; }

    public List<AnswerOption> Options { get; set; } = new();
}

public class AnswerOption
{
    public int Id { get; set; }
    public int QuestionId { get; set; }
    public Question Question { get; set; } = null!;

    public string Text { get; set; } = string.Empty;
    public int Score { get; set; }
}

public class Interpretation
{
    public int Id { get; set; }
    public int TestId { get; set; }
    public Test Test { get; set; } = null!;

    public int MinScore { get; set; }
    public int MaxScore { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Recommendation { get; set; }
}