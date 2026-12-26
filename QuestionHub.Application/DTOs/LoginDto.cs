using System.ComponentModel.DataAnnotations;

namespace QuestionHub.Application.DTOs;

public class LoginDto
{
    [Required]
    [StringLength(30, MinimumLength = 3)]
    public string UserName { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}