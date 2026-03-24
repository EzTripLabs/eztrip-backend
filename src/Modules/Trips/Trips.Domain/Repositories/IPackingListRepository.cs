using Trips.Domain.Aggregates.Trip.PackingList;
using Trips.Domain.Entities.Trip.PackingList;

namespace Trips.Domain.Repositories;

public interface IPackingListRepository
{
	public Task InsertPackingList(PackingList packingList);
	public Task UpdatePackingList(PackingList packingList);
	public Task<PackingList?> FindPackingList(Guid tripId, Guid userId);

	public Task<PackingCategory?> FindCategoryById(Guid categoryId);
	public Task<bool> ExistsCategoryWithSameTemplateKey(Guid packingListId, string templateKey);
	public Task UpsertCategory(PackingCategory category);
	public Task DeleteCategoryById(Guid categoryId);

	public Task UpsertItem(PackingItem item);
	public Task DeleteItemById(Guid itemId);

	public Task<PackingListSummary?> FindSummary(Guid tripId, Guid userId);
}
