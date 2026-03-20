namespace Trips.Domain.Aggregates.Trip.PackingList;

public sealed class PackingListSummary
{
	public Guid Id { get; set; }
	public long Version { get; set; }
	public List<PackingListCategorySummary> Categories { get; set; } = new();
}

public sealed class PackingListCategorySummary
{
	public Guid Id { get; set; }
	public string Name { get; set; }
	public string TemplateKey { get; set; }
	public short SortOrder { get; set; }
	public List<PackingListItemSummary> Items { get; set; } = new();
}

public sealed class PackingListItemSummary
{
	public Guid Id { get; set; }
	public string Title { get; set; }
	public bool Checked { get; set; }
	public short SortOrder { get; set; }
}
