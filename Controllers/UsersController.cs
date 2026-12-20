using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MindQuest.Data;
using MindQuest.DTOs;

namespace MindQuest.Controllers
{
    [ApiController]
    [Route("users")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ApplicationDbContext _db;

        public UsersController(UserManager<IdentityUser> userManager, ApplicationDbContext db)
        {
            _userManager = userManager;
            _db = db;
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUser()
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound("Пользователь не найден.");

            return Ok(new
            {
                Id = user.Id,
                Login = user.UserName
            });
        }

        [HttpGet("me/attempts")]
        public async Task<ActionResult<List<AttemptHistoryItemDto>>> GetMyAttempts()
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var attempts = await _db.TestResults
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CompletedAt)
                .Select(r => new AttemptHistoryItemDto
                {
                    AttemptId = r.Id,
                    TestId = r.TestId,
                    TestTitle = r.TestTitle,
                    TotalScore = r.TotalScore,
                    MaxScore = r.MaxScore,
                    InterpretationTitle = r.InterpretationTitle,
                    CompletedAt = r.CompletedAt
                })
                .ToListAsync();

            return Ok(attempts);
        }

        private string? GetUserId() =>
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
    }
}