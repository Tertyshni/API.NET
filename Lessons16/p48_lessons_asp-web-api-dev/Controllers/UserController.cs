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
            var userId = HttpContext.User.GetUserId();
            var user = await _db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == userId && u.DeletedAt == null);

            if (user == null)
                return NotFound(new { Message = "User not found" });

            return Ok(_mapper.Map<UserDto>(user));
        }

        // Заповнення або оновлення профілю поточного користувача
        [Authorize]
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest model)
        {
            var userId = HttpContext.User.GetUserId();
            var user = await _db.Users
                .FirstOrDefaultAsync(u => u.Id == userId && u.DeletedAt == null);

            if (user == null)
                return NotFound(new { Message = "User not found" });

            user.FirstName = model.FirstName.Trim();
            user.LaststName = model.LastName.Trim();
            user.BirthdayDate = model.BirthdayDate;

            await _db.SaveChangesAsync();

            return Ok(new
            {
                Message = "Profile updated",
                Data = _mapper.Map<UserDto>(user)
            });
        }

        // Видалення користувача доступне лише адміністратору
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteUser([FromRoute] Guid id)
        {
            var user = await _db.Users
                .FirstOrDefaultAsync(u => u.Id == id && u.DeletedAt == null);

            if (user == null)
                return NotFound(new { Message = "User not found" });

            // Soft delete: користувач позначається видаленим,
            // а його JWT-токени більше не проходять перевірку.
            user.DeletedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return Ok(new { Message = "User deleted" });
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
                EmailVerificationCodeExpires = DateTime.UtcNow.AddMinutes(10)
            };

            var sendResult = await _emailService.SendEmailAsync(model.Email, "Welcome to our API", $"Your verification code: {newUser.EmailVerificationCode}");

            try
            {
                _db.Users.Add(newUser);
                await _db.SaveChangesAsync();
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

    }
}
