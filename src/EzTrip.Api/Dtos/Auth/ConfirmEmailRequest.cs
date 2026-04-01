using System.ComponentModel.DataAnnotations;

namespace EzTrip.Api.Dtos.Auth;

public record ConfirmEmailRequest([Required] string Token);
