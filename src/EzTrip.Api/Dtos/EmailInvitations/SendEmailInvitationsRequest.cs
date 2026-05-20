namespace EzTrip.Api.Dtos.EmailInvitations;

public sealed record SendEmailInvitationsRequest(IEnumerable<string> Emails);
