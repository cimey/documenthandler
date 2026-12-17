namespace Models.Inputs.UserManagement;

public sealed record UpdateUserProfileRequest(
    [System.ComponentModel.DataAnnotations.StringLength(250)] string? FullName,
    [System.ComponentModel.DataAnnotations.StringLength(20)] string? Phone,
    [System.ComponentModel.DataAnnotations.StringLength(250)] string? Company,
    [System.ComponentModel.DataAnnotations.StringLength(100)] string? Country,
    [System.ComponentModel.DataAnnotations.StringLength(500)] string? Avatar
);
