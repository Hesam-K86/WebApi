using QuestionHub.Application.DTOs;
using QuestionHub.Application.Models;

namespace QuestionHub.Application.Services;

public interface IQuestionService
{
    Task<OperationResult<PagedResult<Question>>>
        GetQuestionsAsync(
            int pageNumber,
            int pageSize,
            string? search,
            string sortOrder);

    Task<OperationResult<Question>>
        GetQuestionAsync(int id);

    Task<OperationResult<Question>>
        CreateQuestionAsync(
            CreateQuestionDto input,
            string userId,
            string author);

    Task<OperationResult<Question>>
        UpdateQuestionAsync(
            int id,
            UpdateQuestionDto input,
            string userId);

    Task<OperationResult<bool>>
        DeleteQuestionAsync(
            int id,
            string userId,
            bool isAdmin);
}