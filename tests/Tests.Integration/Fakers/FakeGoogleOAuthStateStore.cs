using Trips.Domain.Services.User.Auth.External;

namespace Tests.Integration.Fakers;

public class FakeGoogleOAuthStateStore : IOAuthStateStore
{
	private readonly Dictionary<string, OAuthStatePayload> states = [];

	public Task<string> CreateAsync(string? redirectTo)
	{
		var state = $"state-{Guid.NewGuid():N}";
		states[state] = new OAuthStatePayload
		{
			Nonce = "test-nonce",
			CodeVerifier = "test-code-verifier",
			RedirectTo = string.IsNullOrWhiteSpace(redirectTo) ? "/trips" : redirectTo!,
		};

		return Task.FromResult(state);
	}

	public Task<OAuthStatePayload?> GetAsync(string state)
	{
		states.TryGetValue(state, out var payload);
		return Task.FromResult(payload);
	}

	public Task RemoveAsync(string state)
	{
		states.Remove(state);
		return Task.CompletedTask;
	}

	public void Seed(string state, OAuthStatePayload payload)
	{
		states[state] = payload;
	}

	public void Reset()
	{
		states.Clear();
	}
}
