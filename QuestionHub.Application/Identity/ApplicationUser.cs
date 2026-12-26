
using Microsoft.AspNetCore.Identity;

namespace QuestionHub.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
