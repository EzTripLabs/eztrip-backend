namespace Trips.Domain.Services.Trip.Packing.Patch.Payloads;

public record CategoryPayload(
	Guid Id,
	string Name,
	string? TemplateKey,
	short? SortOrder
);
