using System.Data;
using Dapper;
using Dapper.Contrib.Extensions;
using Trips.Domain.Aggregates.Trip.PackingList;
using Trips.Domain.Entities.Trip.PackingList;
using Trips.Domain.Repositories;

namespace Trips.Infrastructure.Repositories;

public class PackingListRepository : IPackingListRepository
{
	private readonly IDbConnection connection;
	private readonly IDbTransaction transaction;

	public PackingListRepository(IDbConnection connection, IDbTransaction transaction = null)
	{
		this.connection = connection;
		this.transaction = transaction;
	}

	public async Task InsertPackingList(PackingList packingList)
	{
		var dao = PackingListDao.FromEntity(packingList);

		await connection.InsertAsync(dao, transaction).ConfigureAwait(false);
	}

	public async Task UpdatePackingList(PackingList packingList)
	{
		var dao = PackingListDao.FromEntity(packingList);

		await connection.UpdateAsync(dao, transaction).ConfigureAwait(false);
	}

	public async Task<PackingList?> FindPackingList(Guid tripId, Guid userId)
	{
		var sql = @"
			SELECT *
			FROM packing_lists
			WHERE
				trip_id = @tripId
				AND user_id = @userId
			LIMIT 1
		";

		var result = await connection.QueryFirstOrDefaultAsync<PackingListDao>(
			sql,
			new { tripId, userId },
			transaction
		).ConfigureAwait(false);

		return result?.Export();
	}

	public async Task<PackingCategory?> FindCategoryById(Guid categoryId)
	{
		var sql = @"
			SELECT *
			FROM packing_list_categories
			WHERE id = @categoryId
			LIMIT 1
		";

		var result = await connection.QueryFirstOrDefaultAsync<PackingCategoryDao>(
			sql,
			new { categoryId },
			transaction
		).ConfigureAwait(false);

		return result?.Export();
	}

	public async Task<bool> ExistsCategoryWithSameTemplateKey(Guid packingListId, string templateKey)
	{
		var sql = @"
			SELECT 1
			FROM packing_list_categories
			WHERE 
				packing_list_id = @packingListId
				AND template_key = @templateKey
			LIMIT 1
		";

		return await connection.ExecuteScalarAsync<bool>(
			sql,
			new { packingListId, templateKey },
			transaction
		).ConfigureAwait(false);
	}

	public async Task UpsertCategory(PackingCategory category)
	{
		var sql = @"
			INSERT INTO packing_list_categories
			(id, packing_list_id, name, template_key, sort_order)
			VALUES
			(@Id, @PackingListId, @Name, @TemplateKey, @SortOrder)
			ON CONFLICT (id)
			DO UPDATE SET
				name = EXCLUDED.name,
				template_key = EXCLUDED.template_key,
				sort_order = EXCLUDED.sort_order
		";

		await connection.ExecuteAsync(
			sql,
			new
			{
				category.Id,
				category.PackingListId,
				category.Name,
				category.TemplateKey,
				category.SortOrder
			},
			transaction
		).ConfigureAwait(false);
	}

	public async Task DeleteCategoryById(Guid categoryId)
	{
		var sql = @"
			DELETE FROM packing_list_categories
			WHERE id = @categoryId
		";

		await connection.ExecuteAsync(
			sql,
			new { categoryId },
			transaction
		).ConfigureAwait(false);
	}

	public async Task UpsertItem(PackingItem item)
	{
		var sql = @"
			INSERT INTO packing_list_items
			(id, packing_list_id, packing_list_category_id, title, is_checked, sort_order)
			VALUES
			(@Id, @PackingListId, @PackingListCategoryId, @Title, COALESCE(@IsChecked, FALSE), COALESCE(@SortOrder, 1))
			ON CONFLICT (id)
			DO UPDATE SET
				title = COALESCE(EXCLUDED.title, packing_list_items.title, ''),
				is_checked = COALESCE(EXCLUDED.is_checked, packing_list_items.is_checked, FALSE),
				sort_order = COALESCE(EXCLUDED.sort_order, packing_list_items.sort_order, 1);
		";

		await connection.ExecuteAsync(
			sql,
			new
			{
				item.Id,
				item.PackingListId,
				item.PackingListCategoryId,
				item.Title,
				item.IsChecked,
				item.SortOrder
			},
			transaction
		).ConfigureAwait(false);
	}

	public async Task DeleteItemById(Guid itemId)
	{
		var sql = @"
			DELETE FROM packing_list_items
			WHERE id = @itemId
		";

		await connection.ExecuteAsync(
			sql,
			new { itemId },
			transaction
		).ConfigureAwait(false);
	}

	public async Task<PackingListSummary?> FindSummary(Guid tripId, Guid userId)
	{
		var sql = @"
			SELECT
				pl.id as Id,
				pl.version as Version,
				plc.id as Id,
				plc.name as Name,
				plc.template_key as TemplateKey,
				plc.sort_order as SortOrder,
				pli.id as Id,
				pli.title as Title,
				pli.is_checked as Checked,
				pli.sort_order as SortOrder
			FROM
				packing_lists pl
			LEFT JOIN packing_list_categories plc
				ON plc.packing_list_id = pl.id
			LEFT JOIN packing_list_items pli
				ON pli.packing_list_category_id = plc.id
			WHERE
				pl.trip_id = @tripId
				AND pl.user_id = @userId
			ORDER BY
				plc.sort_order,
				pli.sort_order
		";

		var categoryLookup = new Dictionary<Guid, PackingListCategorySummary>();

		PackingListSummary? summary = null;

		await connection.QueryAsync<
			PackingListSummary,
			PackingListCategorySummary,
			PackingListItemSummary,
			PackingListSummary
		>(
			sql,
			(list, category, item) =>
			{
				if (summary is null)
				{
					summary = new PackingListSummary
					{
						Id = list.Id,
						Version = list.Version,
						Categories = new List<PackingListCategorySummary>()
					};
				}

				if (category is not null && category.Id != Guid.Empty)
				{
					if (!categoryLookup.TryGetValue(category.Id, out var existingCategory))
					{
						existingCategory = category;
						existingCategory.Items = new List<PackingListItemSummary>();

						categoryLookup.Add(existingCategory.Id, existingCategory);

						summary.Categories.Add(existingCategory);
					}

					if (item is not null && item.Id != Guid.Empty)
					{
						existingCategory.Items.Add(item);
					}
				}

				return summary;
			},
			new { tripId, userId },
			transaction,
			splitOn: "Id,Id"
		);

		return summary;
	}
}

#region DAO

[Table("packing_lists")]
public class PackingListDao
{
	[ExplicitKey]
	public Guid id { get; set; }

	public Guid trip_id { get; set; }

	public Guid user_id { get; set; }

	public int version { get; set; }

	public DateTime updated_at { get; set; }

	public static PackingListDao FromEntity(PackingList entity) => new()
	{
		id = entity.Id,
		trip_id = entity.TripId,
		user_id = entity.UserId,
		version = entity.Version,
		updated_at = entity.UpdatedAt
	};

	public PackingList Export()
	{
		return new PackingList(
			id,
			trip_id,
			user_id,
			version,
			updated_at
		);
	}
}

[Table("packing_list_categories")]
public class PackingCategoryDao
{
	[ExplicitKey]
	public Guid id { get; set; }

	public Guid packing_list_id { get; set; }

	public string name { get; set; }

	public string? template_key { get; set; }

	public short? sort_order { get; set; }

	public static PackingCategoryDao FromEntity(PackingCategory entity) => new()
	{
		id = entity.Id,
		packing_list_id = entity.PackingListId,
		name = entity.Name,
		template_key = entity.TemplateKey,
		sort_order = entity.SortOrder
	};

	public PackingCategory Export()
	{
		return new PackingCategory(
			id,
			packing_list_id,
			name,
			template_key,
			sort_order
		);
	}
}

[Table("packing_list_items")]
public class PackingItemDao
{
	[ExplicitKey]
	public Guid id { get; set; }

	public Guid packing_list_id { get; set; }

	public Guid packing_list_category_id { get; set; }

	public string? title { get; set; }

	public bool is_checked { get; set; }

	public short sort_order { get; set; }

	public static PackingItemDao FromEntity(PackingItem entity) => new()
	{
		id = entity.Id,
		packing_list_id = entity.PackingListId,
		packing_list_category_id = entity.PackingListCategoryId,
		title = entity.Title,
		is_checked = entity.IsChecked,
		sort_order = entity.SortOrder
	};

	public PackingItem Export()
	{
		return new PackingItem(
			id,
			packing_list_id,
			packing_list_category_id,
			title,
			is_checked,
			sort_order
		);
	}
}

#endregion
