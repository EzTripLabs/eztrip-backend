using Newtonsoft.Json;
using StackExchange.Redis;
using Trips.Domain.Repositories;

namespace Trips.Infrastructure.Repositories;

public class CacheRepository : ICacheRepository
{
	private readonly IDatabase database;

	public CacheRepository(IConnectionMultiplexer multiplexer)
	{
		database = multiplexer.GetDatabase();
	}

	#region STRING

	public Task SetStringAsync(
		string key,
		string value,
		TimeSpan? expiration = null
	)
	{
		return database.StringSetAsync(
			key,
			value,
			expiration,
			When.Always
		);
	}

	public async Task<string?> GetStringAsync(string key)
	{
		var value = await database.StringGetAsync(key);
		return value.HasValue ? value.ToString() : null;
	}

	public Task RemoveAsync(string key)
		=> database.KeyDeleteAsync(key);

	public Task<bool> ExistsAsync(string key)
		=> database.KeyExistsAsync(key);

	#endregion


	#region GENERIC

	public async Task SetAsync<T>(
		string key,
		T value,
		TimeSpan? expiration = null
	)
	{
		var json = JsonConvert.SerializeObject(value);

		await database.StringSetAsync(
			key,
			json,
			expiry: expiration,
			when: When.Always
		);
	}

	public async Task<T?> GetAsync<T>(string key)
	{
		var value = await database.StringGetAsync(key);

		if (!value.HasValue)
			return default;

		return JsonConvert.DeserializeObject<T>(value);
	}

	#endregion


	#region SET

	public Task AddToSetAsync(string key, string value)
		=> database.SetAddAsync(key, value);

	public Task RemoveFromSetAsync(string key, string value)
		=> database.SetRemoveAsync(key, value);

	public async Task<IReadOnlyList<string>> GetSetMembersAsync(string key)
	{
		var values = await database.SetMembersAsync(key);

		return values
			.Select(x => x.ToString())
			.ToList();
	}

	public Task<long> GetSetLengthAsync(string key)
		=> database.SetLengthAsync(key);

	#endregion


	#region EXPIRATION

	public Task SetExpirationAsync(string key, TimeSpan expiration)
		=> database.KeyExpireAsync(key, expiration);

	#endregion
}
