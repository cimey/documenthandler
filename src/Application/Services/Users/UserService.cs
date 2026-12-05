using Domain.Repositories;
using Models.Inputs.UserManagement;
using Models.Outputs.UserManagement;
using UserEntity = Domain.Entities.User;

namespace Application.Services.Users;

public sealed class UserService(IUserRepository userRepository) : IUserService
{
    public async Task<UserProfileDto?> GetProfileAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByIdAsync(userId, cancellationToken);
        return user is null ? null : ToDto(user);
    }

    public async Task<UserProfileDto?> UpdateProfileAsync(
        Guid userId,
        UpdateUserProfileRequest request,
        CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByIdAsync(userId, cancellationToken);
        if (user is null)
            return null;

        await userRepository.UpdateProfileAsync(
            userId,
            request.FullName,
            request.Phone,
            request.Company,
            request.Country,
            request.Avatar,
            cancellationToken);

        // Fetch updated user
        var updated = await userRepository.GetByIdAsync(userId, cancellationToken);
        return updated is null ? null : ToDto(updated);
    }

    private static UserProfileDto ToDto(UserEntity user)
    {
        return new UserProfileDto(
            user.Id,
            user.Email,
            user.EmailVerified,
            user.FullName,
            user.Phone,
            user.Company,
            user.Country,
            user.Avatar,
            user.CreatedAtUtc,
            user.LastLoginUtc
        );
    }
}
