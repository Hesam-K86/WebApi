using System.ComponentModel.DataAnnotations;

namespace QuestionHub.Application.Models;

public class Question
{
    [Key]
    public int Uid { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Author { get; set; } = string.Empty;

    public string UserId { get; set; } = string.Empty;
    public int Votes { get; set; }
}