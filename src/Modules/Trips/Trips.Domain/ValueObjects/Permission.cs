namespace Trips.Domain.ValueObjects;

public record struct Permission(string Module, string Value);


public static class PermissionExtensions
{
	public static IEnumerable<Permission> FillWithDefaults(this IEnumerable<Permission> existing)
	{
		return existing.FillWithDefaults(DefaultPermissions.ForCommonParticipant());
	}

	public static IEnumerable<Permission> FillWithDefaults(this IEnumerable<Permission> existing, IEnumerable<Permission> defaults)
	{
		// Pegar os módulos já existentes
		var existingModules = existing.Select(p => p.Module).ToHashSet();

		// Filtrar só os defaults que ainda não existem
		var missingDefaults = defaults.Where(d => !existingModules.Contains(d.Module));

		// Combinar
		return existing.Concat(missingDefaults);
	}
}
