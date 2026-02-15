using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Trips.Domain.Entities.User;
using Trips.Domain.Entities.User.Account;

namespace Trips.Application.Auth.Services;

public class TokenService
{
	private readonly JwtSettings jwtSettings;

	public TokenService(IOptions<JwtSettings> jwtSettings)
	{
		this.jwtSettings = jwtSettings.Value;
	}

	public string GenerateAccessToken(User user, Account account)
	{
		var claims = new[]
		{
			new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
			new Claim(JwtRegisteredClaimNames.Email, account.Email),
			new Claim(JwtRegisteredClaimNames.Name, user.Name),
		};

		var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey));
		var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
		var expires = DateTime.Now.AddMinutes(int.Parse(jwtSettings.AccessTokenExpirationMinutes));

		var token = new JwtSecurityToken(
			issuer: jwtSettings.Issuer,
			audience: jwtSettings.Audience,
			claims: claims,
			expires: expires,
			signingCredentials: creds
		);

		return new JwtSecurityTokenHandler().WriteToken(token);
	}

	public (string token, DateTime expiresAt) GenerateRefreshToken()
	{
		var randomBytes = RandomNumberGenerator.GetBytes(64);
		var token = Convert.ToBase64String(randomBytes);
		var expiresAt = DateTime.UtcNow.AddDays(int.Parse(jwtSettings.RefreshTokenExpirationDays));

		return (token, expiresAt);
	}
}

public class JwtSettings
{
	public string Issuer { get; set; }
	public string Audience { get; set; }
	public string SecretKey { get; set; }
	public string AccessTokenExpirationMinutes { get; set; }
	public string RefreshTokenExpirationDays { get; set; }

	public JwtSettings() { }
}
