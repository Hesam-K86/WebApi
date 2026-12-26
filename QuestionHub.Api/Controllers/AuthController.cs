using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using QuestionHub.Api.Services;
using QuestionHub.Application.DTOs;
using QuestionHub.Infrastructure.Identity;

namespace QuestionHub.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ILogger<AuthController> _logger;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly JwtService _jwtService;

        public AuthController(
            ILogger<AuthController> logger,
            UserManager<ApplicationUser> userManager,
            JwtService jwtService)
        {
            _logger = logger;
            _userManager = userManager;
            _jwtService = jwtService;
        }

        [HttpPost("Register")]
        public async Task<ActionResult> Register(RegisterDto input)
        {
            ApplicationUser user = new ApplicationUser
            {
                UserName = input.UserName,
                Email = input.Email
            };

            IdentityResult result = await _userManager.CreateAsync(user, input.Password);

            if (!result.Succeeded)
            {

                _logger.LogWarning(
                    message: $"user not saved becuse"
                    );
                return BadRequest(new
                {
                    Errors = result.Errors.Select(p => p.Description)
                });
            }

            return Ok(new
            {
                Message = "Registration successful."
            });
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDto input)
        {

            ApplicationUser? user = await _userManager.FindByNameAsync(input.UserName);

            if (user == null)
            {
                return Unauthorized(new
                {
                    Message = "نام کاربری یا رمز عبور اشتباه است."
                });
            }

            bool isPasswordValid = await _userManager.CheckPasswordAsync(
                user,
                input.Password);

            if (!isPasswordValid)
            {
                return Unauthorized(new
                {
                    Message = "نام کاربری یا رمز عبور اشتباه است."
                });
            }

            string token = await _jwtService.GenerateTokenAsync(user);

            return Ok(new
            {
                AccessToken = token,
                TokenType = "Bearer",
                ExpiresIn = 1800,
                UserName = user.UserName
            });
        }
    }
}
