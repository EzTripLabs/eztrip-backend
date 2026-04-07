namespace Trips.Domain.Services.User.Auth.External;

public interface IOAuthStateStore
{
	public Task<string> CreateAsync(string? redirectTo);
	public Task<OAuthStatePayload?> GetAsync(string state);
	public Task RemoveAsync(string state);
}
