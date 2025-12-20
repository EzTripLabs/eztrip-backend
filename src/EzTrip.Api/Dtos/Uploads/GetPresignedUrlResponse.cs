namespace EzTrip.Api.Dtos.Uploads;

public sealed record GetPresignedUrlResponse(
	string UploadUrl,
	string Key
);
