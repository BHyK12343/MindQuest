using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MindQuest.Data;
using MindQuest.DTOs;
using MindQuest.Models;

namespace MindQuest.Controllers;

[ApiController]
[Route("tests")]
[Authorize]
public class TestAttemptsController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public TestAttemptsController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpPost("{id:int}/attempts")]
    public async Task<ActionResult<AttemptResultDto>> SubmitAttempt(
        int id, [FromBody] SubmitAttemptRequest request)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                     ?? User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized(new { error = "Пользователь не авторизован." });

        if (request?.Answers is null || request.Answers.Count == 0)
            return BadRequest(new { error = "Необходимо передать ответы." });

        var test = await _db.Tests
            .Include(t => t.Questions)
                .ThenInclude(q => q.Options)
            .Include(t => t.Interpretations)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (test is null)
            return NotFound(new { error = $"Тест {id} не найден." });

        var questionsById = test.Questions.ToDictionary(q => q.Id);
        var answeredIds = new HashSet<int>();
        var savedAnswers = new List<object>();
        var totalScore = 0;

        foreach (var answer in request.Answers)
        {
            if (!questionsById.TryGetValue(answer.QuestionId, out var question))
                return BadRequest(new { error = $"Вопрос {answer.QuestionId} не относится к тесту {id}." });

            if (!answeredIds.Add(answer.QuestionId))
                return BadRequest(new { error = $"Дублирующийся ответ на вопрос {answer.QuestionId}." });

            var option = question.Options.FirstOrDefault(o => o.Id == answer.OptionId);
            if (option is null)
                return BadRequest(new { error = $"Вариант {answer.OptionId} не найден для вопроса {answer.QuestionId}." });

            totalScore += option.Score;
            savedAnswers.Add(new
            {
                questionId = question.Id,
                optionId = option.Id,
                score = option.Score
            });
        }

        if (answeredIds.Count != test.Questions.Count)
            return BadRequest(new
            {
                error = $"Нужно ответить на все вопросы. Ожидалось {test.Questions.Count}, получено {answeredIds.Count}."
            });

        var maxScore = test.MaxScore > 0
            ? test.MaxScore
            : test.Questions.Sum(q => q.Options.Count > 0 ? q.Options.Max(o => o.Score) : 0);

        var interpretation = test.Interpretations
            .FirstOrDefault(i => totalScore >= i.MinScore && totalScore <= i.MaxScore);

        var result = new TestResult
        {
            UserId = userId,
            TestId = test.Id,
            TestTitle = test.Title,
            TotalScore = totalScore,
            MaxScore = maxScore,
            InterpretationTitle = interpretation?.Title,
            InterpretationDescription = interpretation?.Description,
            InterpretationRecommendation = interpretation?.Recommendation,
            AnswersJson = JsonSerializer.Serialize(savedAnswers),
            CompletedAt = DateTime.UtcNow
        };

        _db.TestResults.Add(result);
        await _db.SaveChangesAsync();

        return Ok(new AttemptResultDto
        {
            AttemptId = result.Id,
            TestId = result.TestId,
            TestTitle = result.TestTitle,
            TotalScore = result.TotalScore,
            MaxScore = result.MaxScore,
            InterpretationTitle = result.InterpretationTitle,
            InterpretationDescription = result.InterpretationDescription,
            InterpretationRecommendation = result.InterpretationRecommendation,
            CompletedAt = result.CompletedAt
        });
    }
}