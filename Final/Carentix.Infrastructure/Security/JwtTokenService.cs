using System.IdentityModel.Tokens.Jwt; 
using System.Security.Claims;
using System.Text; 
using Carentix.Application.DTOs;
using Carentix.Application.Interfaces; 
using Carentix.Infrastructure.Configuration; 
using Carentix.Domain.Entities; 
using Microsoft.Extensions.Options; 
using Microsoft.IdentityModel.Tokens;
using Carentix.Domain.Entities;
using Carentix.Domain.Enums;

namespace Carentix.Infrastructure.Security;
public class JwtTokenService(IOptions<JwtSettings> options) : ITokenService
{
	public AuthResponse Create(CustomerAccount user)
	{
		var settings = options.Value;
		var expires = DateTime.UtcNow.AddMinutes(settings.ExpiresMinutes);
		var claims = new[]
		{
			new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
			new Claim(ClaimTypes.Email, user.Email),
			new Claim(ClaimTypes.Role, user.Role.ToString())
		};
		var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key));
		var token = new JwtSecurityToken(
			settings.Issuer,
			settings.Audience,
			claims,
			expires: expires,
			signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

		return new AuthResponse(
			new JwtSecurityTokenHandler().WriteToken(token),
			expires,
			user.Email,
			user.Role.ToString());
	}
}
