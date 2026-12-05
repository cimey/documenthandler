using Domain.Entities;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public sealed class UserRepository(ApplicationDbContext dbContext) : IUserRepository
{
    public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    public async Task<User?> GetByAuthSubjectAsync(string authSubject, CancellationToken cancellationToken = default)
    {
        return await dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.AuthSubject == authSubject, cancellationToken);
    }

    public async Task<User> AddAsync(User user, CancellationToken cancellationToken = default)
    {
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync(cancellationToken);
        return user;
    }

    public async Task UpdateLastLoginAsync(Guid userId, DateTime lastLoginUtc, CancellationToken cancellationToken = default)
    {
        await dbContext.Users
            .Where(u => u.Id == userId)
            .ExecuteUpdateAsync(s => s.SetProperty(u => u.LastLoginUtc, lastLoginUtc), cancellationToken);
    }

    public async Task UpdateProfileAsync(
        Guid userId,
        string? fullName,
        string? phone,
        string? company,
        string? country,
        string? avatar,
        CancellationToken cancellationToken = default)
    {
        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if (user is null)
            return;

        if (!string.IsNullOrWhiteSpace(fullName))
            user.FullName = fullName;
        user.Phone = phone;
        user.Company = company;
        user.Country = country;
        if (!string.IsNullOrWhiteSpace(avatar))
            user.Avatar = avatar;

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
