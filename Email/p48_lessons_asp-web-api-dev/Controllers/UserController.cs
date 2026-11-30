using System.Security.Claims;
using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using p48_lessons_asp.Data;
using p48_lessons_asp.DTO.User;
using p48_lessons_asp.Extensions;
using p48_lessons_asp.Models.UserRequestModels;
using p48_lessons_asp.Services.Email;
using p48_lessons_asp.Services.Kdf;
using p48_lessons_asp.Services.Random;

namespace p48_lessons_asp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly DataContext _db;
        private readonly IValidator<CreateUserRequest> _userValidator;
        private readonly IKdfService _kdfService;
        private readonly IRandomService _randomService;
        private readonly ILogger<UserController> _logger;
        private readonly IMapper _mapper;
        private readonly IEmailService _emailService;
        private const int MaxEmailCodeAttempts = 5;
        private static readonly TimeSpan EmailCodeLifetime = TimeSpan.FromMinutes(10);
        public UserController(DataContext db, 
            IValidator<CreateUserRequest> userValidator, 
            IRandomService randomService, 
            IKdfService kdfService, 
            ILogger<UserController> logger, 
            IMapper mapper, 
            IEmailService emailService)
        {
            _db = db;
            _userValidator = userValidator;
            _randomService = randomService;
            _kdfService = kdfService;
            _logger = logger;
            _mapper = mapper;
            _emailService = emailService;
        }

        [Authorize]
        [HttpGet]
        [Route("profile")]
        public async Task<IActionResult> GetCurrentProfile()
        {
            return Ok(HttpContext.User.GetUserId() + " Role: "+ HttpContext.User.GetUserRole());
        }

        [HttpPost]
        public async Task<IActionResult> CreateNewUser([FromBody] CreateUserRequest model)
        {
            var validationResult = await _userValidator.GetErrorsAsync(model);
            if (validationResult != null)
            {
                return new ObjectResult(new
                {
                    StatusCode = 400,
                    Message="Validation error",
                    Errors = validationResult
                }){StatusCode = 400};
            }
            var salt = _randomService.RandomString(10);
            Data.Entity.User newUser = new()
            {
                Login = model.Login,
                PasswordHash = _kdfService.GetDerivedKey(model.Password, salt),
                PasswordSalt = salt,
                Email = model.Email,
                EmailVerificationCode = _randomService.ConfirmCode(6),
                EmailVerificationCodeExpires = DateTime.UtcNow.Add(EmailCodeLifetime),
                EmailCodeAttempts = 0
            };

            try
            {
                _db.Users.Add(newUser);
                await _db.SaveChangesAsync();
                var sendResult = await _emailService.SendEmailAsync(model.Email, "Email confirmation", $"Your verification code: {newUser.EmailVerificationCode}");
                if (!sendResult)
                {
                    _logger.LogWarning("Verification email could not be sent to {Email}", model.Email);
                    return StatusCode(503, new { StatusCode = 503, Message = "User created, but verification email could not be sent. Use resend endpoint." });
                }
                _logger.LogInformation("Successfully created new User with ID: {userId}", newUser.Id);
                return new ObjectResult(new
                {
                    StatusCode = 201,
                    Message="User created",
                    Data = _mapper.Map<UserDto>(newUser)
                }){StatusCode = 201};
            }
            catch(OperationCanceledException ex)
            {
                _logger.LogError(ex, "New user not saved. Database trouble");
                return new ObjectResult(new
                {
                    StatusCode = 503,
                    Message="Service unavaliable",
                    data = (object) null!
                }){StatusCode = StatusCodes.Status503ServiceUnavailable};
            }
        }


        public record ConfirmEmailRequest(string Email, string Code);
        public record ResendEmailCodeRequest(string Email);

        [AllowAnonymous]
        [HttpPost("confirm-email")]
        public async Task<IActionResult> ConfirmEmail([FromBody] ConfirmEmailRequest model)
        {
            if (string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.Code))
                return BadRequest(new { StatusCode = 400, Message = "Email and code are required" });

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == model.Email && u.DeletedAt == null);
            if (user == null)
                return NotFound(new { StatusCode = 404, Message = "User not found" });
            if (user.IsEmailConfirmed)
                return Ok(new { StatusCode = 200, Message = "Email already confirmed" });
            if (user.EmailCodeAttempts >= MaxEmailCodeAttempts)
                return StatusCode(429, new { StatusCode = 429, Message = "Too many attempts. Request a new code." });
            if (string.IsNullOrEmpty(user.EmailVerificationCode) || user.EmailVerificationCodeExpires == null || user.EmailVerificationCodeExpires <= DateTime.UtcNow)
            {
                user.EmailVerificationCode = null;
                user.EmailVerificationCodeExpires = null;
                await _db.SaveChangesAsync();
                return BadRequest(new { StatusCode = 400, Message = "Verification code has expired. Request a new code." });
            }

            if (!string.Equals(user.EmailVerificationCode, model.Code, StringComparison.Ordinal))
            {
                user.EmailCodeAttempts++;
                if (user.EmailCodeAttempts >= MaxEmailCodeAttempts)
                {
                    user.EmailVerificationCode = null;
                    user.EmailVerificationCodeExpires = null;
                }
                await _db.SaveChangesAsync();
                return BadRequest(new { StatusCode = 400, Message = "Invalid verification code", AttemptsLeft = Math.Max(0, MaxEmailCodeAttempts - user.EmailCodeAttempts) });
            }

            user.IsEmailConfirmed = true;
            user.EmailVerificationCode = null;
            user.EmailVerificationCodeExpires = null;
            user.EmailCodeAttempts = 0;
            await _db.SaveChangesAsync();
            return Ok(new { StatusCode = 200, Message = "Email successfully confirmed" });
        }

        [AllowAnonymous]
        [HttpPost("resend-email-code")]
        public async Task<IActionResult> ResendEmailCode([FromBody] ResendEmailCodeRequest model)
        {
            if (string.IsNullOrWhiteSpace(model.Email))
                return BadRequest(new { StatusCode = 400, Message = "Email is required" });

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == model.Email && u.DeletedAt == null);
            // Generic response prevents revealing whether an email is registered.
            if (user == null || user.IsEmailConfirmed)
                return Ok(new { StatusCode = 200, Message = "If the account exists and needs confirmation, a new code has been sent." });

            user.EmailVerificationCode = _randomService.ConfirmCode(6);
            user.EmailVerificationCodeExpires = DateTime.UtcNow.Add(EmailCodeLifetime);
            user.EmailCodeAttempts = 0;
            await _db.SaveChangesAsync();

            var sent = await _emailService.SendEmailAsync(user.Email!, "Email confirmation", $"Your new verification code: {user.EmailVerificationCode}");
            if (!sent)
                return StatusCode(503, new { StatusCode = 503, Message = "Could not send verification email. Try again later." });

            return Ok(new { StatusCode = 200, Message = "If the account exists and needs confirmation, a new code has been sent." });
        }

    }
}
