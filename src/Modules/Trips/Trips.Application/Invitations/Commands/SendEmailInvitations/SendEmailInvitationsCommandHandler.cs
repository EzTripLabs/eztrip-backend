using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Shared.Kernel.Email.Contracts;
using Shared.Kernel.Settings;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.Invitation;
using Trips.Domain.Repositories;
using Trips.Domain.Services.Trip.Invitations;
using Trips.Domain.Services.User.Auth;

namespace Trips.Application.Invitations.Commands.SendEmailInvitations;

public sealed class SendEmailInvitationsCommandHandler : CommandHandler<SendEmailInvitationsCommand, SendEmailInvitationsResult>
{
	private readonly InvitationGenerator invitationGenerator;
	private readonly AuthEmailMessageFactory authEmailMessageFactory;
	private readonly IEmailQueue emailQueue;
	private readonly EmailInvitationSettings emailInvitationSettings;

	public SendEmailInvitationsCommandHandler(
		ILogger logger,
		IUnitOfWork unitOfWork,
		IMediator mediator,
		InvitationGenerator invitationGenerator,
		AuthEmailMessageFactory authEmailMessageFactory,
		IEmailQueue emailQueue,
		AppSettings appSettings)
		: base(logger, unitOfWork, mediator)
	{
		this.invitationGenerator = invitationGenerator;
		this.authEmailMessageFactory = authEmailMessageFactory;
		this.emailQueue = emailQueue;
		emailInvitationSettings = appSettings.EmailInvitationSettings;
	}

	public override async Task<Result<SendEmailInvitationsResult>> Handle(
		SendEmailInvitationsCommand request,
		CancellationToken cancellationToken)
	{
		var trip = await UnitOfWork.TripRepository.FindById(request.TripId);

		if (trip is null)
			return "Trip not found";

		var inviter = await UnitOfWork.UserRepository.FindById(request.InviterId);

		var allEmails = request.Emails.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
		var errors = new List<EmailInvitationError>();
		var sent = 0;

		foreach (var email in allEmails)
		{
			var existingPending = await UnitOfWork.EmailInvitationRepository
				.FindPendingByEmailAndTrip(email, request.TripId);

			if (existingPending is not null
				&& existingPending.CreatedAt.AddHours(1) < DateTime.UtcNow)
			{
				errors.Add(new EmailInvitationError(
					email,
					"The email {{email}} already has a pending invitation",
					new Dictionary<string, string> { ["email"] = email }
				));
				continue;
			}

			var pendingCount = await UnitOfWork.EmailInvitationRepository
				.CountPendingByEmailAndTrip(email, request.TripId);

			if (pendingCount >= emailInvitationSettings.MaxPendingPerEmail)
			{
				errors.Add(new EmailInvitationError(
					email,
					"Too many pending invitations for the email {{email}}",
					new Dictionary<string, string> { ["email"] = email }
				));
				continue;
			}

			var existingAccount = await UnitOfWork.AccountRepository.FindUniqueByEmail(email);

			if (existingAccount is not null)
			{
				var isParticipant = await UnitOfWork.ParticipantRepository
					.IsParticipant(request.TripId, existingAccount.UserId);

				if (isParticipant)
				{
					errors.Add(new EmailInvitationError(
						email,
						"The email {{email}} belongs to a participant of the trip",
						new Dictionary<string, string> { ["email"] = email }
					));
					continue;
				}
			}

			try
			{
				var invitation = EmailInvitation.Create(
					request.TripId,
					request.InviterId,
					email,
					DateTime.UtcNow.AddDays(emailInvitationSettings.ExpirationDays)
				);

				var tokenPayload = invitationGenerator.Generate(
					invitation.Id,
					InvitationGeneratorStrategy.ForEmailInvitation
				);

				invitation.SetTokenHash(tokenPayload.TokenHash);

				var isExistingUser = existingAccount is not null;

				var invitedUser = existingAccount is not null
					? await UnitOfWork.UserRepository.FindById(existingAccount!.UserId)
					: null;

				await UnitOfWork.EmailInvitationRepository.Insert(invitation);

				var message = await authEmailMessageFactory.CreateTripEmailInvitationMessageAsync(
					email,
					tokenPayload.InvitationUrl,
					trip.Name!,
					inviter.Name ?? string.Empty,
					isExistingUser,
					invitedUser?.Name,
					inviter.Language);

				await emailQueue.EnqueueAsync(message, cancellationToken: cancellationToken);

				DomainEvents.AddRange(invitation.GetDomainEvents());

				sent++;
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, "Failed to send email invitation to {Email} for trip {TripId}", email, request.TripId);
				errors.Add(new EmailInvitationError(
					email,
					"Failed to send invitation to {{email}}",
					new Dictionary<string, string> { ["email"] = email }
				));
			}
		}

		Logger.LogInformation(
			"Sent {SentEmailCount} email invitations for trip {TripId}. Errors: {ErrorCount}",
			sent, request.TripId, errors.Count);

		await DispatchDomainEventsAsync(cancellationToken);

		return Result<SendEmailInvitationsResult>.Success(
			new SendEmailInvitationsResult(sent, errors.AsReadOnly()));
	}
}
