using WebServerBL.Dtos;
using WebServerBL.Entities;

namespace WebServerBL.Services.IServices
{
    public interface IAuthService
    {
        Task<string> Register(RegistrationRequestDto registrationRequestDto);
        Task<LoginResponseDto> Login(LoginRequestDto loginRequestDto);
        Task<LoginResponseDto> QRLogin(QRLoginRequestDto qrLoginRequestDto);
        Task<bool> ChangePassword(ApplicationUser user, ChangePasswordDto changePasswordDto);
        Task<bool> CheckPassword(ApplicationUser user, string currentPassword);
        Task<bool> AssignRole(string email, string roleName);
        Task<bool> AssignRoleById(string id, string roleName);
        Task<bool> RemoveRoleFromUserAsync(string userId, string roleName);
    }
}
