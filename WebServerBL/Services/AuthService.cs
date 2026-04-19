using Microsoft.AspNetCore.Identity;
using WebServerBL.Data;
using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Services.IServices;

namespace WebServerBL.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public AuthService(AppDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, IJwtTokenGenerator jwtTokenGenerator)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<bool> AssignRole(string email, string roleName)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email!.ToLower() == email.ToLower());
            if (user != null)
            {
                if (!_roleManager.RoleExistsAsync(roleName).GetAwaiter().GetResult())
                {
                    _roleManager.CreateAsync(new IdentityRole(roleName)).GetAwaiter().GetResult();
                }
                await _userManager.AddToRoleAsync(user, roleName);
                return true;
            }

            return false;
        }

        public async Task<bool> AssignRoleById(string id, string roleName)
        {
            var user = _context.Users.Find(id);
            if (user != null)
            {
                if (!_roleManager.RoleExistsAsync(roleName).GetAwaiter().GetResult())
                {
                    _roleManager.CreateAsync(new IdentityRole(roleName)).GetAwaiter().GetResult();
                }
                await _userManager.AddToRoleAsync(user, roleName);
                return true;
            }

            return false;
        }

        public async Task<bool> ChangePassword(ApplicationUser user, ChangePasswordDto changePasswordDto)
        {
            var change = await _userManager.ChangePasswordAsync(
                            user,
                            changePasswordDto.CurrentPassword,
                            changePasswordDto.NewPassword);
            return change.Succeeded;
        }

        public async Task<bool> CheckPassword(ApplicationUser user, string currentPassword)
        {
            return await _userManager.CheckPasswordAsync(user, currentPassword);
        }

        public async Task<LoginResponseDto> Login(LoginRequestDto loginRequestDto)
        {
            var user = _context
                            .Users
                            .FirstOrDefault(u => u.UserName!.ToLower() == loginRequestDto.UserName.ToLower()
                            || u.UserCode == loginRequestDto.UserName);

            bool isValid = await _userManager.CheckPasswordAsync(user!, loginRequestDto.Password);
            if (!isValid)
            {
                return new LoginResponseDto();
            }

            var roles = await _userManager.GetRolesAsync(user!);
            var token = _jwtTokenGenerator.GenerateToken(user!, roles);

            UserDto userDto = new()
            {
                Id = user!.Id,
                Email = user.Email!,
                UserCode = user.UserCode!,
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber!,
                AvatarUrl = user.AvatarUrl,
                Roles = roles,
                NumberOfSeconds = user.NumberOfSeconds
            };

            LoginResponseDto loginResponseDto = new()
            {
                User = userDto,
                Token = token
            };

            return loginResponseDto;
        }

        public async Task<LoginResponseDto> QRLogin(QRLoginRequestDto qrLoginRequestDto)
        {
            var user = _context
                            .Users
                            .FirstOrDefault(u => u.QRCode == qrLoginRequestDto.QRCode);

            var roles = await _userManager.GetRolesAsync(user!);
            var token = _jwtTokenGenerator.GenerateToken(user!, roles);

            UserDto userDto = new()
            {
                Id = user!.Id,
                Email = user.Email!,
                UserCode = user.UserCode!,
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber!,
                AvatarUrl = user.AvatarUrl,
                Roles = roles
            };

            LoginResponseDto loginResponseDto = new()
            {
                User = userDto,
                Token = token
            };

            return loginResponseDto;
        }

        public async Task<string> Register(RegistrationRequestDto registrationRequestDto)
        {
            ApplicationUser user = new()
            {
                UserName = registrationRequestDto.Email,
                Email = registrationRequestDto.Email,
                NormalizedEmail = registrationRequestDto.Email!.ToUpper(),
                UserCode = registrationRequestDto.Code!,
                FullName = registrationRequestDto.FullName!,
                PhoneNumber = registrationRequestDto.PhoneNumber,
                EmailConfirmed = true,
                AvatarUrl = registrationRequestDto.AvatarUrl,
                NumberOfSeconds = 5,
            };

            try
            {
                var result = await _userManager.CreateAsync(user, registrationRequestDto.Password!);
                if (result.Succeeded)
                {
                    var userToReturn = _context.Users.First(u => u.UserName == registrationRequestDto.Email);
                    if(registrationRequestDto.RoleName != null)
                    {
                        if (!_roleManager.RoleExistsAsync(registrationRequestDto.RoleName).GetAwaiter().GetResult())
                        {
                            _roleManager.CreateAsync(new IdentityRole(registrationRequestDto.RoleName)).GetAwaiter().GetResult();
                        }
                        await _userManager.AddToRoleAsync(user, registrationRequestDto.RoleName);
                    }
                    UserDto userDto = new()
                    {
                        Id = userToReturn.Id,
                        Email = registrationRequestDto.Email,
                        UserCode = registrationRequestDto.Code!,
                        FullName = registrationRequestDto.FullName!,
                        PhoneNumber = registrationRequestDto.PhoneNumber!,
                        AvatarUrl = registrationRequestDto.AvatarUrl
                    };

                    return userToReturn.Id;
                }
                else
                {
                    return result.Errors.FirstOrDefault()!.Description;
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public async Task<bool> RemoveRoleFromUserAsync(string userId, string roleName)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;

            var result = await _userManager.RemoveFromRoleAsync(user, roleName);
            return result.Succeeded;
        }
    }
}
