using MiniRent.Backend.Dtos.Auth;

namespace MiniRent.Backend.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
    Task<UserProfileDto> RegisterAsync(RegisterDto dto);
    Task<UserProfileDto> GetProfileAsync(Guid userId);
    Task<IEnumerable<UserProfileDto>> GetAllUsersAsync();
    Task DeleteUserAsync(Guid userId);
    Task<UserProfileDto> UpdateProfileAsync(Guid userId, UpdateProfileDto dto);
    Task UpdatePasswordAsync(Guid userId, ChangePasswordDto dto);
    Task ForgotPasswordAsync(ForgotPasswordDto dto);
    Task ResetPasswordAsync(ResetPasswordDto dto);
}


