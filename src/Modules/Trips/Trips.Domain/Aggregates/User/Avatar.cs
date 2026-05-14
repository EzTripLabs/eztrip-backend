using System.Text;

namespace Trips.Domain.Aggregates.User;

public class Avatar
{
	private static readonly AvatarColor[] AvailableColors =
		Enum.GetValues<AvatarColor>();

	public string Url { get; private set; }
	public string Initials { get; private set; }
	public string Color { get; private set; }
	public DateTime UpdatedAt { get; private set; }

	public Avatar(string url, string name, string color, DateTime? updatedAt = null)
	{
		Url = url;
		Initials = GetInitialsFromName(name);
		Color = color.StartsWith('#') ? color : AvatarColorMapper.GetHex((AvatarColor)int.Parse(color));
		UpdatedAt = updatedAt ?? DateTime.MinValue;
	}

	public static AvatarColor GetRandomColor()
	{
		var random = new Random();

		var index = random.Next(AvailableColors.Length);

		return AvailableColors[index];
	}

	public static string GetRandomColorHex() =>
		AvatarColorMapper.GetHex(GetRandomColor());

	private static string GetInitialsFromName(string name)
	{
		if (string.IsNullOrWhiteSpace(name))
			return "RD"; // Random rs

		if (name.Length == 2)
			return name.ToUpperInvariant();

		var parts = name.Split(' ');

		if (parts.Length < 2)
			return parts.FirstOrDefault()?.Substring(0, 2).ToUpperInvariant();

		var firstTwoParts = parts[0..2];

		var sb = new StringBuilder(2);

		foreach (var part in firstTwoParts)
		{
			sb.Append(part.AsSpan(0, 1));
		}

		return sb.ToString().ToUpperInvariant();
	}
}

public enum AvatarColor
{
	Blue = 1,
	Green = 2,
	Purple = 3,
	Orange = 4,
	Red = 5,
	Teal = 6,
	Pink = 7,
	Yellow = 8
}

public static class AvatarColorMapper
{
	private static readonly Dictionary<AvatarColor, string> ColorMap = new()
	{
		[AvatarColor.Blue] = "#3B82F6", // blue-500
		[AvatarColor.Green] = "#22C55E", // green-500
		[AvatarColor.Purple] = "#A855F7", // purple-500
		[AvatarColor.Orange] = "#F97316", // orange-500
		[AvatarColor.Red] = "#EF4444", // red-500
		[AvatarColor.Teal] = "#14B8A6", // teal-500
		[AvatarColor.Pink] = "#EC4899", // pink-500
		[AvatarColor.Yellow] = "#EAB308"  // yellow-500
	};

	public static string GetHex(AvatarColor color) => ColorMap[color];
}
