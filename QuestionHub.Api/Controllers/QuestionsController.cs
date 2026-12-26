using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuestionHub.Application.DTOs;
using QuestionHub.Application.Models;
using QuestionHub.Application.Services;
using System.Security.Claims;

namespace QuestionHub.Api.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class QuestionsController : ControllerBase
{
    private readonly IQuestionService _questionService;

    public QuestionsController(
        IQuestionService questionService)
    {
        _questionService = questionService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<Question>>>
        GetQuestions(
            int pageNumber = 1,
            int pageSize = 10,
            string? search = null,
            string sortOrder = "asc")
    {
        OperationResult<PagedResult<Question>> result =
            await _questionService.GetQuestionsAsync(
                pageNumber,
                pageSize,
                search,
                sortOrder);

        if (result.Status == OperationStatus.InvalidInput)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "پارامترهای درخواست نامعتبر هستند.",
                Detail = result.ErrorMessage
            });
        }

        if (result.Status != OperationStatus.Success ||
            result.Data is null)
        {
            return Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "دریافت سؤالات ناموفق بود.");
        }

        return Ok(result.Data);
    }

    [HttpGet("{id:Int}")]
    public async Task<ActionResult<Question>>
        GetQuestion(int id)
    {
        OperationResult<Question> result =
            await _questionService.GetQuestionAsync(id);

        if (result.Status == OperationStatus.NotFound)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "سؤال پیدا نشد.",
                Detail = $"سؤالی با شناسه {id} وجود ندارد."
            });
        }

        if (result.Status != OperationStatus.Success ||
            result.Data is null)
        {
            return Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "دریافت سؤال ناموفق بود.");
        }

        return Ok(result.Data);
    }

    [HttpPost]
    public async Task<ActionResult<Question>>
        CreateQuestion(CreateQuestionDto input)
    {
        string? userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        string author = User.Identity?.Name
            ?? string.Empty;

        OperationResult<Question> result =
            await _questionService.CreateQuestionAsync(
                input,
                userId,
                author);

        if (result.Status == OperationStatus.InvalidInput)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "اطلاعات ورودی نامعتبر است.",
                Detail = result.ErrorMessage
            });
        }

        if (result.Status != OperationStatus.Success ||
            result.Data is null)
        {
            return Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "ایجاد سؤال ناموفق بود.");
        }

        Question question = result.Data;

        return CreatedAtAction(
            nameof(GetQuestion),
            new { id = question.Uid },
            question);
    }

    [HttpPut("{id:Int}")]
    public async Task<ActionResult<Question>>
        UpdateQuestion(
            int id,
            UpdateQuestionDto input)
    {
        string? userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        OperationResult<Question> result =
            await _questionService.UpdateQuestionAsync(
                id,
                input,
                userId);

        if (result.Status == OperationStatus.NotFound)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "سؤال پیدا نشد.",
                Detail = $"سؤالی با شناسه {id} وجود ندارد."
            });
        }

        if (result.Status == OperationStatus.Forbidden)
        {
            return Forbid();
        }

        if (result.Status == OperationStatus.Conflict)
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "تعارض در ویرایش سؤال",
                Detail = result.ErrorMessage
            });
        }

        if (result.Status == OperationStatus.InvalidInput)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "اطلاعات ورودی نامعتبر است.",
                Detail = result.ErrorMessage
            });
        }

        if (result.Status != OperationStatus.Success ||
            result.Data is null)
        {
            return Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "ویرایش سؤال ناموفق بود.");
        }

        return Ok(result.Data);
    }

    [HttpDelete("{id:Int}")]
    public async Task<ActionResult>
        DeleteQuestion(int id)
    {
        string? userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        bool isAdmin = User.IsInRole("Admin");

        OperationResult<bool> result =
            await _questionService.DeleteQuestionAsync(
                id,
                userId,
                isAdmin);

        if (result.Status == OperationStatus.NotFound)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "سؤال پیدا نشد.",
                Detail = $"سؤالی با شناسه {id} وجود ندارد."
            });
        }

        if (result.Status == OperationStatus.Forbidden)
        {
            return Forbid();
        }

        if (result.Status == OperationStatus.Conflict)
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "تعارض در حذف سؤال",
                Detail = result.ErrorMessage
            });
        }

        if (result.Status != OperationStatus.Success ||
            !result.Data)
        {
            return Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "حذف سؤال ناموفق بود.");
        }

        return NoContent();
    }
}