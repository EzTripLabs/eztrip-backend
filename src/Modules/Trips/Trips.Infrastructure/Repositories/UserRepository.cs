using System.Data;
using Trips.Domain.Entities.User;
using Trips.Domain.Repositories;
using Dapper;
using Dapper.Contrib.Extensions;

namespace Trips.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
	private readonly IDbConnection connection;
	private readonly IDbTransaction transaction;

	public UserRepository(IDbConnection connection, IDbTransaction transaction = null)
	{
		this.connection = connection;
		this.transaction = transaction;
	}

	public async Task<User> FindById(Guid id)
	{
		var sql = @"
			SELECT
				u.id,
				u.name,
				u.avatar_path,
				u.avatar_color,
				u.active,
				u.created_at,
				u.updated_at
			FROM users u
			WHERE u.id = @id
		";

		var dao = await connection.QueryFirstOrDefaultAsync<UserDao>(sql, new { id }, transaction).ConfigureAwait(false);

		if (dao is null)
			return null;

		return dao.Export();
	}

	public async Task<User> FindByAccountId(Guid accountId)
	{
		var sql = @"
			SELECT
				u.id,
				u.name,
				u.avatar_path,
				u.avatar_color,
				u.active,
				u.created_at,
				u.updated_at
			FROM accounts a
			INNER JOIN users u ON u.id = a.user_id
			WHERE a.id = @accountId AND a.active is true
		";

		var dao = await connection.QueryFirstOrDefaultAsync<UserDao>(sql, new { accountId }, transaction).ConfigureAwait(false);

		if (dao is null)
			return null;

		return dao.Export();
	}

	public async Task Insert(User user)
	{
		var dao = UserDao.FromEntitie(user);

		await connection.InsertAsync(dao, transaction).ConfigureAwait(false);
	}
	
	public async Task Update(User user)
	{
		var dao = UserDao.FromEntitie(user);

		await connection.UpdateAsync(dao, transaction).ConfigureAwait(false);
	}
}

[Table("users")]
public class UserDao
{
	[ExplicitKey]
	public Guid id { get; private set; }
	public string name { get; private set; }
	public string avatar_path { get; private set; }
	public string avatar_color { get; private set; }
	public bool active { get; set; }
	public DateTime created_at { get; private set; }
	public DateTime updated_at { get; private set; }

	public static UserDao FromEntitie(User entitie) => new()
	{
		id = entitie.Id,
		name = entitie.Name,
		avatar_path = entitie.AvatarPath,
		avatar_color = entitie.AvatarColor,
		active = entitie.Active,
		created_at = entitie.CreatedAt,
		updated_at = entitie.UpdatedAt,
	};

	public User Export() => new(id, name, avatar_path, avatar_color, active, created_at, updated_at);
}
