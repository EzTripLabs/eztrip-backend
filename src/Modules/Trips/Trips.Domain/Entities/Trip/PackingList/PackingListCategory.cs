namespace Trips.Domain.Entities.Trip.PackingList;

public class PackingCategory
{
	public Guid Id { get; private set; }
	public Guid PackingListId { get; private set; }
	public string Name { get; private set; }
	public string? TemplateKey { get; private set; }
	public short? SortOrder { get; private set; }

	public PackingCategory(
		Guid id,
		Guid packingListId,
		string name,
		string? templateKey,
		short? sortOrder
	)
	{
		Id = id;
		PackingListId = packingListId;
		Name = name;
		TemplateKey = templateKey;
		SortOrder = sortOrder;
	}
}
