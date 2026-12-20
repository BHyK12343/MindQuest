using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MindQuest.Data;
using MindQuest.DTOs;

namespace MindQuest.Controllers;

[ApiController]
[Route("tests")]
[Authorize]
public class TestsController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public TestsController(ApplicationDbContext db)
    {
        _db = db;
    }
    [HttpGet]
    [ProducesResponseType(typeof(List<TestListItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TestListItemDto>>> GetTests()
    {
        var tests = await _db.Tests
            .AsNoTracking()
            .OrderBy(t => t.Id)
            .Select(t => new TestListItemDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                MaxScore = t.MaxScore,
                QuestionsCount = t.Questions.Count
            })
            .ToListAsync();

        return Ok(tests);
    }
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TestDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TestDetailsDto>> GetTestById(int id)
    {
        var test = await _db.Tests
            .AsNoTracking()
            .Include(t => t.Questions.OrderBy(q => q.Order))
                .ThenInclude(q => q.Options)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (test is null)
            return NotFound(new { error = $"Тест {id} не найден." });

        var dto = new TestDetailsDto
        {
            Id = test.Id,
            Title = test.Title,
            Description = test.Description,
            MaxScore = test.MaxScore,
            Questions = test.Questions
                .OrderBy(q => q.Order)
                .ThenBy(q => q.Id)
                .Select(q => new QuestionDto
                {
                    Id = q.Id,
                    Text = q.Text,
                    Order = q.Order,
                    Options = q.Options
                        .OrderBy(o => o.Id)
                        .Select(o => new AnswerOptionDto
                        {
                            Id = o.Id,
                            Text = o.Text
                        })
                        .ToList()
                })
                .ToList()
        };

        return Ok(dto);
    }
}