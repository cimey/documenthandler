using Domain.Entities;

namespace Domain.Repositories;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<User?> GetByAuthSubjectAsync(string authSubject, CancellationToken cancellationToken = default);
    Task<User> AddAsync(User user, CancellationToken cancellationToken = default);
    Task UpdateLastLoginAsync(Guid userId, DateTime lastLoginUtc, CancellationToken cancellationToken = default);
    Task UpdateProfileAsync(Guid userId, string? fullName, string? phone, string? company, string? country, string? avatar, CancellationToken cancellationToken = default);
}
