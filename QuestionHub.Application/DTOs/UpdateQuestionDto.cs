
using System.ComponentModel.DataAnnotations;

namespace QuestionHub.Application.DTOs;

public class UpdateQuestionDto
{
    [Required(ErrorMessage = "عنوان سؤال الزامی است.")]
    [StringLength(
        200,
        MinimumLength = 10,
        ErrorMessage = "عنوان سؤال باید بین 10 تا 200 کاراکتر باشد."
    )]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "نام نویسنده الزامی است.")]
    [StringLength(
        100,
        ErrorMessage = "نام نویسنده نمی‌تواند بیشتر از 100 کاراکتر باشد."
    )]
    public string Author { get; set; } = string.Empty;
}
