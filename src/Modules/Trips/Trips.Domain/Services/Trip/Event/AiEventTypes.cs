namespace Trips.Domain.Services.Trip.Event;

public static class AiEventTypes
{
	public const string Underground = "underground";
	public const string Gastronomic = "gastronomic";
	public const string Adventure = "adventure";
	public const string Museum = "museum";
	public const string Nature = "nature";
	public const string Nightlife = "nightlife";
	public const string Cultural = "cultural";

	public static readonly IReadOnlySet<string> Allowed = new HashSet<string>(
		StringComparer.OrdinalIgnoreCase
	)
	{
		Underground,
		Gastronomic,
		Adventure,
		Museum,
		Nature,
		Nightlife,
		Cultural,
	};

	public static bool IsValid(string type) => Allowed.Contains(type);
}
