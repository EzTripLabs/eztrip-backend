using Microsoft.Extensions.Logging;
using Trips.Domain.Entities.Trip.PackingList;
using Trips.Domain.Repositories;
using Trips.Domain.Services.Trip.Packing.Patch.Operations;

namespace Trips.Domain.Services.Trip.Packing.Patch;

public class PackingListPatchOperationsService
{
	private readonly ILogger logger;
	private readonly IUnitOfWork unitOfWork;
	private readonly PackingList packingList;

	public PackingListPatchOperationsService(
		ILogger logger,
		IUnitOfWork unitOfWork,
		PackingList packingList
	)
	{
		this.logger = logger;
		this.unitOfWork = unitOfWork;
		this.packingList = packingList;
	}

	public async Task<(int AppliedVersion, bool ConflictHint)> ApplyOperations(
		int baseVersion,
		IEnumerable<PackingPatchOperation> operations
	)
	{
		if (baseVersion < packingList.Version)
		{
			logger.LogWarning(
				message: "Packing list patch operations applied with base version lower than current packing list version. This may lead to conflicts. Trip {TripId}, Participant {UserId}, BaseVersion {BaseVersion}, CurrentVersion {CurrentVersion}",
				packingList.TripId,
				packingList.UserId,
				baseVersion,
				packingList.Version
			);

			return (packingList.Version, true);
		}

		foreach (var operation in operations)
		{
			switch (operation)
			{
				case CategoryCreateOperation op:
					await ApplyCategoryCreate(op);
					break;

				case CategoryDeleteOperation op:
					await ApplyCategoryDelete(op);
					break;

				case ItemUpsertOperation op:
					await ApplyItemUpsert(op);
					break;

				case ItemDeleteOperation op:
					await ApplyItemDelete(op);
					break;

				case TemplateApplyOperation op:
					await ApplyTemplateApply(op);
					break;
			}
		}

		packingList.UpdateVersion();

		await unitOfWork.PackingListRepository.UpdatePackingList(packingList);

		return (packingList.Version, false);
	}

	private async Task ApplyCategoryCreate(CategoryCreateOperation op)
	{
		if (
			!string.IsNullOrWhiteSpace(op.Category.TemplateKey)
			&& await unitOfWork.PackingListRepository.ExistsCategoryWithSameTemplateKey(
				packingList.Id,
				op.Category.TemplateKey
			)
		)
		{
			logger.LogError(
				message: "Failed to apply category create operation. Category with same template key already exists in the packing list. Trip {TripId}, Participant {UserId}, TemplateKey {TemplateKey}",
				packingList.TripId,
				packingList.UserId,
				op.Category.TemplateKey
			);

			return;
		}

		var category = new PackingCategory(
			op.Category.Id,
			packingList.Id,
			op.Category.Name,
			op.Category.TemplateKey,
			op.Category.SortOrder
		);

		await unitOfWork.PackingListRepository.UpsertCategory(category);
	}

	private async Task ApplyCategoryDelete(CategoryDeleteOperation op)
	{
		await unitOfWork.PackingListRepository.DeleteCategoryById(op.CategoryId);
	}

	private async Task ApplyItemUpsert(ItemUpsertOperation op)
	{
		var category = await unitOfWork.PackingListRepository.FindCategoryById(op.CategoryId);

		if (category is null)
			return;

		var item = new PackingItem(
			op.Item.Id,
			packingList.Id,
			op.CategoryId,
			op.Item.Title,
			op.Item.Checked,
			op.Item.SortOrder
		);

		await unitOfWork.PackingListRepository.UpsertItem(item);
	}

	private async Task ApplyItemDelete(ItemDeleteOperation op)
	{
		await unitOfWork.PackingListRepository.DeleteItemById(op.ItemId);
	}

	private async Task ApplyTemplateApply(TemplateApplyOperation op)
	{
		foreach (var categoryTemplate in op.Categories)
		{
			var category = new PackingCategory(
				categoryTemplate.Id,
				packingList.Id,
				categoryTemplate.Name,
				categoryTemplate.TemplateKey,
				categoryTemplate.SortOrder
			);

			await unitOfWork.PackingListRepository.UpsertCategory(category);

			foreach (var itemTemplate in categoryTemplate.Items)
			{
				var item = new PackingItem(
					itemTemplate.Id,
					packingList.Id,
					category.Id,
					itemTemplate.Title,
					itemTemplate.Checked,
					itemTemplate.SortOrder
				);

				await unitOfWork.PackingListRepository.UpsertItem(item);
			}
		}
	}
}
