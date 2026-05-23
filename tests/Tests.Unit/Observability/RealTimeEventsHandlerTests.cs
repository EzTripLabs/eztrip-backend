using System.Diagnostics;
using EzTrip.Api.RealTime;
using EzTrip.Api.RealTime.Hubs.User;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Shared.Observability;
using Trips.Domain.Events.Trip.Invitation.EmailInvitation;
using Trips.Domain.Repositories;

namespace Tests.Unit.Observability;

public class RealTimeEventsHandlerTests
{
	private readonly ILogger logger = Substitute.For<ILogger>();
	private readonly IUnitOfWork unitOfWork = Substitute.For<IUnitOfWork>();

	[Fact]
	public async Task Handle_ShouldCreateActivity_WhenEventIsProcessed()
	{
		var activities = new List<Activity>();

		using var listener = new ActivityListener();

		listener.ShouldListenTo = source => source.Name == TelemetryConstants.ApplicationSourceName;

		listener.Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData;

		listener.ActivityStarted = a => activities.Add(a);

		ActivitySource.AddActivityListener(listener);

		var hubContext = Substitute.For<IHubContext<UserHub, IUserHubMessages>>();

		var clients = Substitute.For<IHubClients<IUserHubMessages>>();

		var singleClient = Substitute.For<IUserHubMessages>();

		hubContext.Clients.Returns(clients);

		clients.Group(Arg.Any<string>()).Returns(singleClient);
		clients.User(Arg.Any<string>()).Returns(singleClient);

		var handler = new RealTimeEventsHandler(
			logger,
			unitOfWork,
			hubContext);

		var domainEvent = new EmailInvitationCreatedDomainEvent(
			Guid.NewGuid(),
			Guid.NewGuid(),
			"test@test.com",
			DateTime.UtcNow.AddDays(1));

		await handler.Handle(domainEvent, CancellationToken.None);

		var activity = Assert.Single(activities, a => a.DisplayName.StartsWith("SignalR:"));
		Assert.NotNull(activity);
		Assert.Contains("EmailInvitationCreated", activity.DisplayName);
		Assert.Equal("EmailInvitationCreated", activity.GetTagItem(TelemetryTags.SignalrEvent));
		Assert.Equal(typeof(EmailInvitationCreatedDomainEvent).FullName, activity.GetTagItem(TelemetryTags.SignalrEventType));
	}

	[Fact]
	public async Task Handle_ShouldSetErrorStatus_WhenHandlerThrows()
	{
		var activities = new List<Activity>();

		using var listener = new ActivityListener();

		listener.ShouldListenTo = source => source.Name == TelemetryConstants.ApplicationSourceName;

		listener.Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData;

		listener.ActivityStarted = a => activities.Add(a);

		ActivitySource.AddActivityListener(listener);

		var hubContext = Substitute.For<IHubContext<UserHub, IUserHubMessages>>();

		hubContext.Clients.Returns(ci => throw new InvalidOperationException("signalr error"));

		var handler = new RealTimeEventsHandler(
			logger,
			unitOfWork,
			hubContext);

		var domainEvent = new EmailInvitationCreatedDomainEvent(
			Guid.NewGuid(),
			Guid.NewGuid(),
			"test@test.com",
			DateTime.UtcNow.AddDays(1));

		await Assert.ThrowsAsync<InvalidOperationException>(() =>
			handler.Handle(domainEvent, CancellationToken.None));

		var activity = Assert.Single(activities, a => a.DisplayName.StartsWith("SignalR:"));
		Assert.NotNull(activity);
		Assert.Equal(ActivityStatusCode.Error, activity.Status);
	}
}
