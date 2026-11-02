using Application.Interfaces;
using Domain.Entities;
using Domain.Repositories;

namespace Application.Services;

public sealed class UserProvisioningService(IUserRepository userRepository) : IUserProvisioningService
{
    public async Task<Guid> ProvisionAsync(
        string authSubject,
        string authProvider,
        string email,
        bool emailVerified,
        string fullName,
        string? avatar,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        var existing = await userRepository.GetByAuthSubjectAsync(authSubject, cancellationToken);

        if (existing is not null)
        {
            await userRepository.UpdateLastLoginAsync(existing.Id, now, cancellationToken);
            return existing.Id;
        }

        // First login — provision a new local user record
        var user = new User
        {
            Id = Guid.NewGuid(),
            AuthSubject = authSubject,
            AuthProvider = authProvider,
            Email = email,
            EmailVerified = emailVerified,
            FullName = string.IsNullOrWhiteSpace(fullName) ? email : fullName,
            Avatar = avatar,
            CreatedAtUtc = now,
            LastLoginUtc = now,
            IsActive = true
        };

        var created = await userRepository.AddAsync(user, cancellationToken);
        return created.Id;
    }
}
