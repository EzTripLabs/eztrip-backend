using Trips.Domain.Aggregates.User;

namespace EzTrip.Api.Dtos.Auth;

public record AuthResponse(string AccessToken, UserSummary UserSummary);
