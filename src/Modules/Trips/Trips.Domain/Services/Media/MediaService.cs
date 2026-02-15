using Trips.Domain.Repositories;

namespace Trips.Domain.Services.Media;

public class MediaService
{
	private readonly IUnitOfWork unitOfWork;

	public MediaService(IUnitOfWork unitOfWork) => this.unitOfWork = unitOfWork;

	public async Task<string?> GetUserAvatarUrl(Guid userId)
	{
		var user = await unitOfWork.UserRepository.FindById(userId);

		if (user is null || user.AvatarPath is null)
			return null;

		return await unitOfWork.StorageRepository.GeneratePresignedGetAsync(
			user.AvatarPath,
			TimeSpan.FromMinutes(10)
		);
	}
}
