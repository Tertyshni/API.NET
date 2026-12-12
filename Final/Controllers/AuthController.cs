using Carentix.Application.DTOs;using Carentix.Application.Interfaces;using FluentValidation;using Microsoft.AspNetCore.Mvc;
using Carentix.Domain.Enums;
namespace Carentix.Controllers;
[ApiController][Route("api/auth")]
public class AuthController(IAuthService auth,IValidator<RegisterRequest> registerValidator,IValidator<LoginRequest> loginValidator):ControllerBase{
 [HttpPost("register")]public async Task<IActionResult> Register(RegisterRequest r){await registerValidator.ValidateAndThrowAsync(r);return Ok(await auth.RegisterAsync(r));}
 [HttpPost("login")]public async Task<IActionResult> Login(LoginRequest r){await loginValidator.ValidateAndThrowAsync(r);return Ok(await auth.LoginAsync(r));}
 [HttpGet("confirm-email")]public async Task<IActionResult> ConfirmEmail([FromQuery]string email,[FromQuery]string token){await auth.ConfirmEmailAsync(email,token);return Ok(new{message="Email confirmed."});}
 [HttpPost("forgot-password")]public async Task<IActionResult> ForgotPassword([FromQuery]string email){await auth.RequestPasswordResetAsync(email);return Ok(new{message="If the account exists, a reset message has been sent."});}
 [HttpPost("reset-password")]public async Task<IActionResult> ResetPassword([FromQuery]string email,[FromQuery]string token,[FromQuery]string newPassword){await auth.ResetPasswordAsync(email,token,newPassword);return Ok(new{message="Password changed."});}
}
