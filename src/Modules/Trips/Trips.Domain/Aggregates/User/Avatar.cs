using System.Text;

namespace Trips.Domain.Aggregates.User;

public class Avatar
{
	public string Url { get; private set; }
	public string Initials { get; private set; }
	public string Color { get; private set; }

	public Avatar(string url, string initials, string color)
	{
		Url = url;
		Initials = initials;
		Color = color;
	}

	public Avatar(string url)
	{
		Url = url;
	}

	public Avatar(string name, string color)
	{
		Initials = GetInitialsFromName(name);
		Color = color;
	}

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
