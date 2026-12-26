using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using QuestionHub.Application.Models;
using QuestionHub.Infrastructure.Identity;


namespace QuestionHub.Infrastructure.Data
{
    public class QuestionHubDbContext : IdentityDbContext<ApplicationUser>
    {
        public DbSet<Question> Questions { get; set; }

        public QuestionHubDbContext(DbContextOptions options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Question>()
                .HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(question => question.UserId)
                .IsRequired(false);
        }
    }
}
