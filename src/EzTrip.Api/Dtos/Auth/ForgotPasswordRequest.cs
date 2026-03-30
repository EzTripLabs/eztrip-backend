using System.ComponentModel.DataAnnotations;

namespace EzTrip.Api.Dtos.Auth;

public record ForgotPasswordRequest([EmailAddress] string Email);
