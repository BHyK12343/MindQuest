using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MindQuest.Data;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// 1. База данных SQLite
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Настройка Identity 
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// 3. Настройка JWT (токены)
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var key = Encoding.UTF8.GetBytes(jwtSettings["SigningKey"]!);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

builder.Services.AddAuthorization();
builder.Services.AddControllers();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate(); // если ещё не вызываете

    if (!db.Tests.Any())
    {
        var test = new MindQuest.Models.Test
        {
            Title = "Шкала стресса",
            Description = "Оценка уровня стресса за последние 2 недели",
            MaxScore = 6,
            Questions = new()
            {
                new()
                {
                    Text = "Как часто вы чувствовали напряжение?",
                    Order = 1,
                    Options = new()
                    {
                        new() { Text = "Никогда", Score = 0 },
                        new() { Text = "Иногда", Score = 1 },
                        new() { Text = "Часто", Score = 2 },
                        new() { Text = "Почти всегда", Score = 3 }
                    }
                },
                new()
                {
                    Text = "Как часто вы испытывали тревогу?",
                    Order = 2,
                    Options = new()
                    {
                        new() { Text = "Никогда", Score = 0 },
                        new() { Text = "Иногда", Score = 1 },
                        new() { Text = "Часто", Score = 2 },
                        new() { Text = "Почти всегда", Score = 3 }
                    }
                }
            },
            Interpretations = new()
            {
                new() { MinScore = 0, MaxScore = 2, Title = "Низкий стресс", Description = "Уровень стресса в норме." },
                new() { MinScore = 3, MaxScore = 4, Title = "Умеренный стресс", Description = "Стоит обратить внимание на отдых.", Recommendation = "Попробуйте дыхательные практики." },
                new() { MinScore = 5, MaxScore = 6, Title = "Высокий стресс", Description = "Высокий уровень напряжения.", Recommendation = "Рекомендуется консультация специалиста." }
            }
        };

        db.Tests.Add(test);
        db.SaveChanges();
    }
}
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseDefaultFiles();     // чтобы "/" открывал index.html
app.UseStaticFiles();      // раздача файлов из wwwroot
app.UseAuthorization();

app.MapControllers();

app.Run();