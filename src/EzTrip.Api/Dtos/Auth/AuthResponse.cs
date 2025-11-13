using Trips.Domain.Entities.User;

namespace EzTrip.Api.Dtos.Auth;

public record AuthResponse(string AccessToken, User User);
