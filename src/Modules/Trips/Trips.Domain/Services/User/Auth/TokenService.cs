using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Shared.Kernel.Settings;
using Trips.Domain.Entities.User.Account;

namespace Trips.Domain.Services.User.Auth;

public class TokenService
{
	private readonly JwtSettings jwtSettings;

	public TokenService(AppSettings appSettings)
	{
		jwtSettings = appSettings.JwtSettings;
	}

	public string GenerateAccessToken(Entities.User.User user, Account account)
	{
		var claims = new[]
		{
			new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
			new Claim(JwtRegisteredClaimNames.Email, account.Email),
			new Claim(JwtRegisteredClaimNames.Name, user.Name),
		};

		var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey));
		var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
		var expires = DateTime.UtcNow.AddMinutes(int.Parse(jwtSettings.AccessTokenExpirationMinutes));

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
		var lifetime = TimeSpan.FromDays(int.Parse(jwtSettings.RefreshTokenExpirationDays));

		return GenerateOpaqueToken(lifetime);
	}

	public (string token, DateTime expiresAt) GenerateActionToken(TimeSpan lifetime)
	{
		return GenerateOpaqueToken(lifetime);
	}

	public string ComputeSha256Hash(string value)
	{
		var bytes = Encoding.UTF8.GetBytes(value);
		var hash = SHA256.HashData(bytes);
		return Convert.ToHexString(hash);
	}

	private static (string token, DateTime expiresAt) GenerateOpaqueToken(TimeSpan lifetime)
	{
		var randomBytes = RandomNumberGenerator.GetBytes(64);
		var token = Convert.ToBase64String(randomBytes);
		var expiresAt = DateTime.UtcNow.Add(lifetime);

		return (token, expiresAt);
	}
}
