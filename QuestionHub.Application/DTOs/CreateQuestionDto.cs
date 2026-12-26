using System.ComponentModel.DataAnnotations;

namespace QuestionHub.Application.DTOs;

public class CreateQuestionDto
{
    [Required(ErrorMessage = "عنوان سؤال الزامی است.")]
    [StringLength(
        200,
        MinimumLength = 10,
        ErrorMessage = "عنوان سؤال باید بین 10 تا 200 کاراکتر باشد."
    )]
    public string Title { get; set; } = string.Empty;
}