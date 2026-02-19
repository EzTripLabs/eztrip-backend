namespace Trips.Domain.Repositories;

public interface ICacheRepository
{
	#region STRING

	public Task SetStringAsync(
		string key,
		string value,
		TimeSpan? expiration = null
	);

	public Task<string?> GetStringAsync(string key);

	public Task RemoveAsync(string key);

	public Task<bool> ExistsAsync(string key);

	#endregion


	#region GENERIC OBJECT

	public Task SetAsync<T>(
		string key,
		T value,
		TimeSpan? expiration = null
	);

	public Task<T?> GetAsync<T>(string key);

	#endregion


	#region SET

	public Task AddToSetAsync(string key, string value);

	public Task RemoveFromSetAsync(string key, string value);

	public Task<IReadOnlyList<string>> GetSetMembersAsync(string key);

	public Task<long> GetSetLengthAsync(string key);

	#endregion


	#region KEY MANAGEMENT

	public Task SetExpirationAsync(string key, TimeSpan expiration);

	#endregion
}
