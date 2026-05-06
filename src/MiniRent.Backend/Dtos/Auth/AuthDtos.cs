namespace MiniRent.Backend.Dtos.Auth;

public record LoginDto(string Username, string Password);

public record RegisterDto(
    string Username,
    string Password,
    string FullName,
    string Email,
    string Phone,
    string Role
);

public record AuthResponseDto(
    string Token,
    string Username,
    string FullName,
    string Role,
    DateTime ExpiresAt
);

public record UserProfileDto(
    Guid Id,
    string Username,
    string FullName,
    string Role,
    DateTime CreatedAt,
    string? Email = null,
    string? Phone = null
);

public record UpdateProfileDto(
    string FullName,
    string Email,
    string Phone
);

public record ChangePasswordDto(
    string CurrentPassword,
    string NewPassword
);

public record ForgotPasswordDto(string UsernameOrEmail);

public record ResetPasswordDto(
    string Username,
    string ResetToken,
    string NewPassword
);


