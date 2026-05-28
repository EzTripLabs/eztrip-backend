using System.Diagnostics;
using System.Security.Claims;
using EzTrip.Api.Middlewares;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Shared.Observability;
using Trips.Domain.Entities.Trip.Participant;
using Trips.Domain.Repositories;

namespace Tests.Unit.Observability;

public class ParticipantContextMiddlewareTests
{
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
	private readonly ICacheRepository _cacheRepository = Substitute.For<ICacheRepository>();
	private readonly ILogger<ParticipantContextMiddleware> _logger = Substitute.For<ILogger<ParticipantContextMiddleware>>();

	private readonly ParticipantContextMiddleware _middleware;

    public ParticipantContextMiddlewareTests()
    {
        _middleware = new ParticipantContextMiddleware(_unitOfWork, _cacheRepository, _logger);
    }

    [Fact]
    public async Task InvokeAsync_ShouldCreateActivity_WithTags_WhenParticipantFound()
    {
        var activities = new List<Activity>();
        using var listener = new ActivityListener();
        listener.ShouldListenTo = source => source.Name == TelemetryConstants.ApplicationSourceName;
        listener.Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData;
        listener.ActivityStarted = a => activities.Add(a);
        ActivitySource.AddActivityListener(listener);

        var tripId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var httpContext = CreateHttpContext(tripId, userId);

        var participant = new Participant(tripId, userId, true, true, DateTime.UtcNow, DateTime.UtcNow);

        _unitOfWork.ParticipantRepository
            .FindByTripIdAndUserId(tripId, userId)
            .Returns(participant);
        _unitOfWork.ParticipantRepository
            .FindPermissions(tripId, userId)
            .Returns([]);

        var nextInvoked = false;
        RequestDelegate next = ctx =>
        {
            nextInvoked = true;
            return Task.CompletedTask;
        };

        await _middleware.InvokeAsync(httpContext, next);

        Assert.True(nextInvoked);
        var activity = Assert.Single(activities, a => a.DisplayName.StartsWith("Middleware:"));
        Assert.NotNull(activity);
        Assert.Equal(tripId.ToString(), activity.GetTagItem(TelemetryTags.ParticipantTripId));
        Assert.Equal(userId.ToString(), activity.GetTagItem(TelemetryTags.ParticipantUserId));
        Assert.Equal(true, activity.GetTagItem(TelemetryTags.ParticipantFound));
        Assert.NotEqual(ActivityStatusCode.Error, activity.Status);
    }

    [Fact]
    public async Task InvokeAsync_ShouldSetFoundFalse_WhenNoParticipant()
    {
        var activities = new List<Activity>();
        using var listener = new ActivityListener();
        listener.ShouldListenTo = source => source.Name == TelemetryConstants.ApplicationSourceName;
        listener.Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData;
        listener.ActivityStarted = a => activities.Add(a);
        ActivitySource.AddActivityListener(listener);

        var tripId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var httpContext = CreateHttpContext(tripId, userId);

        _unitOfWork.ParticipantRepository
            .FindByTripIdAndUserId(tripId, userId)
            .Returns(Task.FromResult<Participant?>(null));

        RequestDelegate next = ctx => Task.CompletedTask;
        await _middleware.InvokeAsync(httpContext, next);

        var activity = Assert.Single(activities, a => a.DisplayName.StartsWith("Middleware:"));
        Assert.NotNull(activity);
        Assert.Equal(false, activity.GetTagItem(TelemetryTags.ParticipantFound));
    }

    [Fact]
    public async Task InvokeAsync_ShouldNotSetTripTags_WhenNoTripId()
    {
        var activities = new List<Activity>();
        using var listener = new ActivityListener();
        listener.ShouldListenTo = source => source.Name == TelemetryConstants.ApplicationSourceName;
        listener.Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData;
        listener.ActivityStarted = a => activities.Add(a);
        ActivitySource.AddActivityListener(listener);

        var httpContext = new DefaultHttpContext();

        RequestDelegate next = ctx => Task.CompletedTask;
        await _middleware.InvokeAsync(httpContext, next);

        Assert.Empty(activities);
    }

    private static DefaultHttpContext CreateHttpContext(Guid tripId, Guid userId)
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Request.RouteValues = new RouteValueDictionary
        {
            ["tripId"] = tripId.ToString()
        };

        var identity = new ClaimsIdentity(new[]
        {
            new Claim("sub", userId.ToString())
        }, "test");
        httpContext.User = new ClaimsPrincipal(identity);

        return httpContext;
    }
}
