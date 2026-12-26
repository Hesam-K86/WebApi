using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestionHub.Application.DTOs;
using QuestionHub.Application.Models;
using QuestionHub.Infrastructure.Data;
using System.Security.Claims;

namespace QuestionHub.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class QuestionsController : ControllerBase
    {
        private readonly QuestionHubDbContext _context;
        private readonly ILogger<QuestionsController> _logger;

        public QuestionsController(QuestionHubDbContext context, ILogger<QuestionsController> logger)
        {
            _context = context;
            _logger = logger;
        }


        [HttpGet]
        public async Task<ActionResult<PagedResult<Question>>> GetQuestions(
            int pageNumber = 1,
            int pageSize = 10,
            string? search = null,
            string sortOrder = "asc"
            )
        {
            if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
            {
                return BadRequest(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "پارامترهای صفحه‌بندی نامعتبر هستند.",
                    Detail = "pageNumber باید حداقل 1 و pageSize باید بین 1 تا 100 باشد."
                });
            }

            if (search is not null && search.Length > 100)
            {
                return BadRequest(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "عبارت جست‌وجو بیش از حد طولانی است.",
                    Detail = "عبارت جست‌وجو نمی‌تواند بیشتر از 100 کاراکتر باشد."
                });
            }

            if (sortOrder != "asc" && sortOrder != "desc")
            {
                return BadRequest(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "ترتیب مرتب‌سازی نامعتبر است.",
                    Detail = "sortOrder فقط می‌تواند asc یا desc باشد."
                });
            }

            IQueryable<Question> query = _context.Questions.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(question =>
                    question.Title.Contains(search) ||
                    question.Author.Contains(search));
            }

            int totalCount = await query.CountAsync();

            int totalPages = (int)Math.Ceiling(
                (double)totalCount / pageSize
            );

            if (sortOrder == "desc")
            {
                query = query.OrderByDescending(question => question.Uid);
            }
            else
            {
                query = query.OrderBy(question => question.Uid);
            }

            List<Question> questions = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            PagedResult<Question> result = new PagedResult<Question>
            {
                Items = questions,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = totalPages
            };

            return Ok(result);
        }


        [HttpGet("{id:int}")]
        public async Task<ActionResult<Question>> GetQuestion(int id)
        {
            Question? question = await _context
                .Questions
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Uid == id);

            return question is null ? NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "سؤال پیدا نشد.",
                Detail = $"سؤالی با شناسه {id} وجود ندارد."
            }) : Ok(question);
        }

        [HttpPost]
        public async Task<ActionResult<Question>> CreatQuestion(
    CreateQuestionDto input)
        {
            string? userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            Question question = new Question
            {
                Title = input.Title,
                Author = User.Identity?.Name ?? string.Empty,
                UserId = userId,
                Votes = 0
            };

            _context.Questions.Add(question);

            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "A new question was created with Uid {QuestionUid}",
                question.Uid
            );

            return CreatedAtAction(
                nameof(GetQuestion),
                new { id = question.Uid },
                question
            );
        }


        [HttpPut("{id:int}")]
        public async Task<ActionResult<Question>> UpdateQuestion(
            int id,
            UpdateQuestionDto updateQuestionDto)
        {
            Question? question = await _context.Questions
                .FirstOrDefaultAsync(
                    questionItem => questionItem.Uid == id);

            if (question is null)
            {
                _logger.LogWarning(
                    "Update failed because question {QuestionUid} was not found.",
                    id);

                return NotFound(new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "سؤال پیدا نشد.",
                    Detail = $"سؤالی با شناسه {id} وجود ندارد."
                });
            }

            string? userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            if (question.UserId is null ||
                question.UserId != userId)
            {
                _logger.LogWarning(
                    "User {UserId} attempted to update question {QuestionUid} without ownership.",
                    userId,
                    id);

                return Forbid();
            }

            question.Title = updateQuestionDto.Title;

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

                return Conflict(new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "تعارض در ویرایش سؤال",
                    Detail = "اطلاعات سؤال هم‌زمان تغییر کرده است. دوباره تلاش کنید."
                });
            }

            _logger.LogInformation(
                "Question {QuestionUid} was updated successfully.",
                id);

            return Ok(question);
        }


        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteQuestion(int id)
        {
            Question? question = await _context.Questions
                .FirstOrDefaultAsync(
                    questionItem => questionItem.Uid == id);

            if (question is null)
            {
                _logger.LogWarning(
                    "Delete failed because question {QuestionUid} was not found.",
                    id);

                return NotFound(new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "سؤال پیدا نشد.",
                    Detail = $"سؤالی با شناسه {id} پیدا نشد."
                });
            }

            string? userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            bool isOwner = question.UserId == userId;
            bool isAdmin = User.IsInRole("Admin");

            if (!isOwner && !isAdmin)
            {
                _logger.LogWarning(
                    "User {UserId} attempted to delete question {QuestionUid} without permission.",
                    userId,
                    id);

                return Forbid();
            }

            _context.Questions.Remove(question);

            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Question {QuestionUid} was deleted by user {UserId}.",
                id,
                userId);

            return NoContent();
        }

        [HttpGet("protected")]
        public IActionResult GetProtected()
        {
            return Ok(new
            {
                Message = "JWT authentication successful.",
                UserName = User.Identity?.Name
            });
        }
    }
}
