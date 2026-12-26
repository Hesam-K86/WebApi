using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QuestionHub.Application.DTOs;
using QuestionHub.Application.Models;
using QuestionHub.Application.Services;
using QuestionHub.Infrastructure.Data;

namespace QuestionHub.Infrastructure.Services;

public class QuestionService : IQuestionService
{
    private readonly QuestionHubDbContext _context;
    private readonly ILogger<QuestionService> _logger;

    public QuestionService(
        QuestionHubDbContext context,
        ILogger<QuestionService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<OperationResult<PagedResult<Question>>>
        GetQuestionsAsync(
            int pageNumber,
            int pageSize,
            string? search,
            string sortOrder)
    {
        if (pageNumber < 1 ||
            pageSize < 1 ||
            pageSize > 100)
        {
            return OperationResult<
                PagedResult<Question>>.InvalidInput(
                    "pageNumber باید حداقل 1 و pageSize باید بین 1 تا 100 باشد.");
        }

        if (search is not null && search.Length > 100)
        {
            return OperationResult<
                PagedResult<Question>>.InvalidInput(
                    "عبارت جست‌وجو نمی‌تواند بیشتر از 100 کاراکتر باشد.");
        }

        string normalizedSortOrder =
            sortOrder?.Trim().ToLowerInvariant() ?? string.Empty;

        if (normalizedSortOrder != "asc" &&
            normalizedSortOrder != "desc")
        {
            return OperationResult<
                PagedResult<Question>>.InvalidInput(
                    "sortOrder فقط می‌تواند asc یا desc باشد.");
        }

        IQueryable<Question> query = _context.Questions
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            string searchText = search.Trim();

            query = query.Where(question =>
                question.Title.Contains(searchText) ||
                question.Author.Contains(searchText));
        }

        int totalCount = await query.CountAsync();

        int totalPages = (int)Math.Ceiling(
            (double)totalCount / pageSize);

        if (normalizedSortOrder == "desc")
        {
            query = query.OrderByDescending(
                question => question.Uid);
        }
        else
        {
            query = query.OrderBy(
                question => question.Uid);
        }

        long skipCount =
            ((long)pageNumber - 1) * pageSize;

        if (skipCount > int.MaxValue)
        {
            return OperationResult<
                PagedResult<Question>>.InvalidInput(
                    "شماره صفحه بیش از حد مجاز است.");
        }

        List<Question> questions = await query
            .Skip((int)skipCount)
            .Take(pageSize)
            .ToListAsync();

        PagedResult<Question> pagedResult =
            new PagedResult<Question>
            {
                Items = questions,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = totalPages
            };

        return OperationResult<
            PagedResult<Question>>.Success(pagedResult);
    }

    public async Task<OperationResult<Question>>
        GetQuestionAsync(int id)
    {
        Question? question = await _context.Questions
            .AsNoTracking()
            .FirstOrDefaultAsync(
                item => item.Uid == id);

        if (question is null)
        {
            return OperationResult<Question>.NotFound();
        }

        return OperationResult<Question>.Success(question);
    }

    public async Task<OperationResult<Question>>
        CreateQuestionAsync(
            CreateQuestionDto input,
            string userId,
            string author)
    {
        Question question = new Question
        {
            Title = input.Title,
            Author = author,
            UserId = userId,
            Votes = 0
        };

        _context.Questions.Add(question);

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Question {QuestionUid} was created by user {UserId}.",
            question.Uid,
            userId);

        return OperationResult<Question>.Success(question);
    }

    public async Task<OperationResult<Question>>
        UpdateQuestionAsync(
            int id,
            UpdateQuestionDto input,
            string userId)
    {
        Question? question = await _context.Questions
            .FirstOrDefaultAsync(
                item => item.Uid == id);

        if (question is null)
        {
            _logger.LogWarning(
                "Question {QuestionUid} was not found for update.",
                id);

            return OperationResult<Question>.NotFound();
        }

        bool isOwner = question.UserId == userId;

        if (!isOwner)
        {
            _logger.LogWarning(
                "User {UserId} attempted to update question {QuestionUid} without ownership.",
                userId,
                id);

            return OperationResult<Question>.Forbidden();
        }

        question.Title = input.Title;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException exception)
        {
            _logger.LogWarning(
                exception,
                "Concurrency conflict while updating question {QuestionUid}.",
                id);

            return OperationResult<Question>.Conflict(
                "اطلاعات سؤال هم‌زمان تغییر کرده است. دوباره تلاش کنید.");
        }

        _logger.LogInformation(
            "Question {QuestionUid} was updated by user {UserId}.",
            id,
            userId);

        return OperationResult<Question>.Success(question);
    }

    public async Task<OperationResult<bool>>
        DeleteQuestionAsync(
            int id,
            string userId,
            bool isAdmin)
    {
        Question? question = await _context.Questions
            .FirstOrDefaultAsync(
                item => item.Uid == id);

        if (question is null)
        {
            _logger.LogWarning(
                "Question {QuestionUid} was not found for deletion.",
                id);

            return OperationResult<bool>.NotFound();
        }

        bool isOwner = question.UserId == userId;

        if (!isOwner && !isAdmin)
        {
            _logger.LogWarning(
                "User {UserId} attempted to delete question {QuestionUid} without permission.",
                userId,
                id);

            return OperationResult<bool>.Forbidden();
        }

        _context.Questions.Remove(question);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException exception)
        {
            _logger.LogWarning(
                exception,
                "Concurrency conflict while deleting question {QuestionUid}.",
                id);

            return OperationResult<bool>.Conflict(
                "سؤال هم‌زمان تغییر کرده یا حذف شده است. دوباره تلاش کنید.");
        }

        _logger.LogInformation(
            "Question {QuestionUid} was deleted by user {UserId}.",
            id,
            userId);

        return OperationResult<bool>.Success(true);
    }
}