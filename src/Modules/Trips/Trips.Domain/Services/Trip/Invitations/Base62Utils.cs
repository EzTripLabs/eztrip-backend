using System.Numerics;
using System.Text;

namespace Trips.Domain.Services.Trip.Invitations;

internal static class Base62
{
	private const string Alphabet = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

	public static string Encode(ReadOnlySpan<byte> data)
	{
		var value = new BigInteger(data, isUnsigned: true, isBigEndian: true);
		if (value == 0)
			return Alphabet[0].ToString();

		var sb = new StringBuilder();
		while (value > 0)
		{
			value = BigInteger.DivRem(value, 62, out var remainder);
			sb.Insert(0, Alphabet[(int)remainder]);
		}

		return sb.ToString();
	}
}
