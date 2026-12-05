namespace Models.Inputs.UserManagement;

public sealed record UpdateUserProfileRequest(
    string? FullName,
    string? Phone,
    string? Company,
    string? Country,
    string? Avatar
);
