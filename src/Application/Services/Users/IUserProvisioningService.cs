using Domain.Entities;

namespace Application.Services.Users;

public interface IUserProvisioningService
{
    /// <summary>
    /// Looks up a user by Auth0 sub claim. If not found, creates a new local user record.
    /// Updates last login timestamp on every call.
    /// Returns the local user Id.
    /// </summary>
    Task<Guid> ProvisionAsync(string authSubject, string authProvider, string email, bool emailVerified, string fullName, string? avatar, CancellationToken cancellationToken = default);
}
