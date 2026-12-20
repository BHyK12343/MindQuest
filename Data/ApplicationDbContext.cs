using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore; // или IdentityDbContext<IdentityUser>, как у вас
using Microsoft.EntityFrameworkCore;
using MindQuest.Models;

namespace MindQuest.Data;

// Используйте тот базовый класс, который у вас уже есть:
// IdentityDbContext<IdentityUser> или DbContext + Identity настройки
public class ApplicationDbContext : IdentityDbContext<IdentityUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Test> Tests => Set<Test>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<AnswerOption> AnswerOptions => Set<AnswerOption>();
    public DbSet<Interpretation> Interpretations => Set<Interpretation>();
    public DbSet<TestResult> TestResults => Set<TestResult>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Test>()
            .HasMany(t => t.Questions)
            .WithOne(q => q.Test)
            .HasForeignKey(q => q.TestId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Question>()
            .HasMany(q => q.Options)
            .WithOne(o => o.Question)
            .HasForeignKey(o => o.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Test>()
            .HasMany(t => t.Interpretations)
            .WithOne(i => i.Test)
            .HasForeignKey(i => i.TestId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TestResult>(b =>
        {
            b.HasOne(r => r.Test)
                .WithMany()
                .HasForeignKey(r => r.TestId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasIndex(r => new { r.UserId, r.CompletedAt });
        });
    }
}