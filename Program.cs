using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MindQuest.Data;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// 1. Áàçà äàííûõ SQLite
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Íàñòðîéêà Identity 
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// 3. Íàñòðîéêà JWT (òîêåíû)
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
    db.Database.Migrate(); 

    if (!db.Tests.Any())
    {
        var test = new MindQuest.Models.Test
        {
            Title = "Øêàëà ñòðåññà",
            Description = "Îöåíêà óðîâíÿ ñòðåññà çà ïîñëåäíèå 2 íåäåëè",
            MaxScore = 6,
            Questions = new()
            {
                new()
                {
                    Text = "Êàê ÷àñòî âû ÷óâñòâîâàëè íàïðÿæåíèå?",
                    Order = 1,
                    Options = new()
                    {
                        new() { Text = "Íèêîãäà", Score = 0 },
                        new() { Text = "Èíîãäà", Score = 1 },
                        new() { Text = "×àñòî", Score = 2 },
                        new() { Text = "Ïî÷òè âñåãäà", Score = 3 }
                    }
                },
                new()
                {
                    Text = "Êàê ÷àñòî âû èñïûòûâàëè òðåâîãó?",
                    Order = 2,
                    Options = new()
                    {
                        new() { Text = "Íèêîãäà", Score = 0 },
                        new() { Text = "Èíîãäà", Score = 1 },
                        new() { Text = "×àñòî", Score = 2 },
                        new() { Text = "Ïî÷òè âñåãäà", Score = 3 }
                    }
                }
            },
            Interpretations = new()
            {
                new() { MinScore = 0, MaxScore = 2, Title = "Íèçêèé ñòðåññ", Description = "Óðîâåíü ñòðåññà â íîðìå." },
                new() { MinScore = 3, MaxScore = 4, Title = "Óìåðåííûé ñòðåññ", Description = "Ñòîèò îáðàòèòü âíèìàíèå íà îòäûõ.", Recommendation = "Ïîïðîáóéòå äûõàòåëüíûå ïðàêòèêè." },
                new() { MinScore = 5, MaxScore = 6, Title = "Âûñîêèé ñòðåññ", Description = "Âûñîêèé óðîâåíü íàïðÿæåíèÿ.", Recommendation = "Ðåêîìåíäóåòñÿ êîíñóëüòàöèÿ ñïåöèàëèñòà." }
            }
        };

        db.Tests.Add(test);
        db.SaveChanges();
    }
}
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseDefaultFiles();     
app.UseStaticFiles();      
app.UseAuthorization();

app.MapControllers();

app.Run();
