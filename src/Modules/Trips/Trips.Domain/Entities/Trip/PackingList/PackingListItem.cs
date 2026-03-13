namespace Trips.Domain.Entities.Trip.PackingList;

public class PackingItem
{
	public Guid Id { get; private set; }
	public Guid PackingListId { get; private set; }
	public Guid PackingListCategoryId { get; private set; }
	public string Title { get; private set; }
	public bool IsChecked { get; private set; }
	public short SortOrder { get; private set; }

	public PackingItem(
		Guid id,
		Guid packingListId,
		Guid packingListCategoryId,
		string title,
		bool isChecked,
		short sortOrder
	)
	{
		Id = id;
		PackingListId = packingListId;
		PackingListCategoryId = packingListCategoryId;
		Title = title;
		IsChecked = isChecked;
		SortOrder = sortOrder;
	}

	public void Update(string? title, bool? isChecked, short? sortOrder)
	{
		if (!string.IsNullOrWhiteSpace(title))
			Title = title;

		if (isChecked.HasValue)
			IsChecked = isChecked.Value;

		if (sortOrder.HasValue)
			SortOrder = sortOrder.Value;
	}
}
