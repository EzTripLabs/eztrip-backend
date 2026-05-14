using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Aggregates.User;
using Trips.Domain.Repositories;

namespace Trips.Application.Users.Commands.UpdateProfile;

public sealed class UpdateUserProfileCommandHandler : CommandHandler<UpdateUserProfileCommand, UserSummary>
{
	public UpdateUserProfileCommandHandler(ILogger logger, IUnitOfWork unitOfWork, IMediator mediator)
		: base(logger, unitOfWork, mediator) { }

	public override async Task<Result<UserSummary>> Handle(UpdateUserProfileCommand request, CancellationToken cancellationToken)
	{
		var user = await UnitOfWork.UserRepository.FindById(request.UserId);

		if (user is null || !user.Active)
			return Result<UserSummary>.Failure(new Error("User not found"));

		string oldAvatarPath = null;

		string newAvatarPath = null;

		if (!string.IsNullOrWhiteSpace(request.AvatarImageTempPath))
		{
			oldAvatarPath = user.AvatarPath;

			newAvatarPath = $"users/{request.UserId}/avatar/{Guid.CreateVersion7()}";

			await UnitOfWork.StorageRepository.MoveAsync(request.AvatarImageTempPath, newAvatarPath, cancellationToken);

			user.UpdateAvatarPath(newAvatarPath);
		}
		else if (request.AvatarDeleteImage)
		{
			oldAvatarPath = user.AvatarPath;

			user.ClearAvatarPath();
		}

		user.UpdateProfile(request.Name, request.AvatarColor);

		using (var transaction = UnitOfWork.StartTransaction())
		{
			try
			{
				var unitOfWorkTx = UnitOfWork.WithTransaction(transaction);

				await unitOfWorkTx.UserRepository.Update(user);

				transaction.Commit();
			}
			catch (Exception ex)
			{
				transaction.Rollback();

				Logger.LogError(ex, "Failed to update profile for user {UserId}", request.UserId);

				if (!string.IsNullOrWhiteSpace(request.AvatarImageTempPath)
					&& !string.IsNullOrWhiteSpace(newAvatarPath))
				{
					await UnitOfWork.StorageRepository.MoveAsync(newAvatarPath, request.AvatarImageTempPath, cancellationToken);
				}

				throw;
			}
		}

		if (!string.IsNullOrWhiteSpace(request.AvatarImageTempPath))
			await UnitOfWork.StorageRepository.DeleteAsync(request.AvatarImageTempPath, cancellationToken);

		if (!string.IsNullOrWhiteSpace(oldAvatarPath))
			await UnitOfWork.StorageRepository.DeleteAsync(oldAvatarPath, cancellationToken);

		Logger.LogInformation("Profile updated for user {UserId}", request.UserId);

		return Result<UserSummary>.Success(new UserSummary(user));
	}
}
