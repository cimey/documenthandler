namespace Models.Outputs.UserManagement;

public sealed record UserProfileDto(
    Guid Id,
    string Email,
    bool EmailVerified,
    string FullName,
    string? Phone,
    string? Company,
    string? Country,
    string? Avatar,
    DateTime CreatedAtUtc,
    DateTime? LastLoginUtc
);
