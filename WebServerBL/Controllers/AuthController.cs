using Azure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Extensions;
using WebServerBL.Services.IServices;

namespace WebServerBL.Controllers
{
    [EnableRateLimiting("api")]
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IFileService _fileService;
        private readonly IUserService _userService;
        private readonly UserManager<ApplicationUser> _userManager;
        protected ResponseDto _response;

        public AuthController(IAuthService authService, IFileService fileService, IUserService userService, UserManager<ApplicationUser> userManager)
        {
            _authService = authService;
            _fileService = fileService;
            _response = new ResponseDto();
            _userService = userService;
            _userManager = userManager;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromForm] RegistrationRequestDto model)
        {
            if (model.file != null)
            {
                model.AvatarUrl = _fileService.AddAttachment(model.file);
            }

            var errorMessage = await _authService.Register(model);

            if (!string.IsNullOrEmpty(errorMessage))
            {
                _response.IsSuccess = false;
                _response.Message = errorMessage;
                return BadRequest(_response);
            }
            _response.Message = "Registration Success";
            return Ok(_response);
        }

        [HttpPost("add-user")]
        public async Task<IActionResult> AddUser([FromForm] AddUserRequestDto model)
        {
            if(await _userService.CheckUserByCode(model.Code))
            {
                _response.Message = "Tài khoản đã tồn tại";
                return BadRequest(_response);
            }

            if (model.file != null)
            {
                model.AvatarUrl = _fileService.AddAttachment(model.file);
            }

            var errorMessage = await _authService.Register(new RegistrationRequestDto
            {
                Email = model.Code + "@gmail.com",
                Code = model.Code,
                FullName = model.FullName,
                RoleName = model.RoleName,
                Password = "Pa$$w0rd",
                ConfirmPassword = "Pa$$w0rd",
                AvatarUrl = model.AvatarUrl,
                file = model.file
            });

            var user = await _userService.GetUserById(errorMessage);
            if (user != null)
            {
                _response.Result = user;
                _response.Message = "Registration Success";
                return Ok(_response);
            }
            _response.IsSuccess = false;
            _response.Message = errorMessage;
            return BadRequest(_response);
            
        }

        [HttpPost("register-all")]
        public async Task<IActionResult> Register([FromBody] List<RegisterUserDto> registerUserDtos)
        {
            List<ApplicationUser> users = new List<ApplicationUser>();
            List<RegisterUserDto> failRegister = new List<RegisterUserDto>();
            foreach (var userDto in registerUserDtos)
            {
                if (await _userService.CheckUserByCode(userDto.Code)) continue;
                var errorMessage = await _authService.Register(new RegistrationRequestDto
                {
                    Email = userDto.Code + "@gmail.com",
                    Code = userDto.Code,
                    FullName = userDto.FullName,
                    RoleName = "MANAGEMENT",
                    Password = "Pa$$w0rd",
                    ConfirmPassword = "Pa$$w0rd",
                });
                var user = await _userService.GetUserById(errorMessage);
                if (user != null)
                {
                    users.Add(user);
                }
                else
                {
                    failRegister.Add(userDto);
                }
            }

            _response.Result = new { users, failRegister };
            return Ok(_response);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto model)
        {
            var loginResponse = await _authService.Login(model);
            if (loginResponse.User == null)
            {
                _response.IsSuccess = false;
                _response.Message = "Username or password incorrect";
                return BadRequest(_response);
            }
            _response.Result = loginResponse;
            return Ok(_response);
        }

        [HttpPost("assign-role")]
        public async Task<IActionResult> AssignRole([FromBody] AssignRoleRequestDto model)
        {
            var assignRoleSuccessful = await _authService.AssignRoleById(model.Id, model.RoleName!.ToUpper());
            if (!assignRoleSuccessful)
            {
                _response.IsSuccess = false;
                _response.Message = "Error encountered";
                return BadRequest(_response);
            }

            _response.Message = "Successful";
            return Ok(_response);
        }

        [HttpDelete("remove-role/{id}/{roleName}")]
        public async Task<IActionResult> RemoveRole(string id, string roleName)
        {
            var assignRoleSuccessful = await _authService.RemoveRoleFromUserAsync(id, roleName!.ToUpper());
            if (!assignRoleSuccessful)
            {
                _response.IsSuccess = false;
                _response.Message = "Error encountered";
                return BadRequest(_response);
            }

            _response.Message = "Successful";
            return Ok(_response);
        }

        [Authorize]
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto changePasswordDto)
        {
            var currentUser = await _userService.GetUserById(User.GetUserId());
            if (currentUser == null)
            {
                _response.IsSuccess = false;
                _response.Message = "User not found";
            }
            if (!await _authService.CheckPassword(currentUser!, changePasswordDto.CurrentPassword))
            {
                _response.IsSuccess = false;
                _response.Message = "Password incorrect";
                return BadRequest(_response);
            }

            if (await _authService.ChangePassword(currentUser!, changePasswordDto))
            {
                _response.IsSuccess = true;
                _response.Message = "Change successfully";
                return Ok(_response);
            }

            _response.IsSuccess = false;
            _response.Message = "Error during change";
            return BadRequest(_response);
        }

        [HttpPost("reset-password/{code}")]
        public async Task<IActionResult> ResetPassword(string code)
        {
            var user = await _userService.GetUserByCode(code);
            if (user == null)
            {
                _response.IsSuccess = false;
                _response.Message = "User not exists";
                return NotFound(_response);
            }

            var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
            var resetResult = await _userManager.ResetPasswordAsync(user, resetToken, "Pa$$w0rd");

            if (resetResult.Succeeded)
            {
                _response.Message = "Password reset successfully";
                return Ok(_response);
            }

            _response.IsSuccess = false;
            _response.Message = "Error when reset password";
            return BadRequest(_response);
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update()
        {
            var users = await _userService.GetApplicationUsers();

            foreach (var user in users)
            {

                user.Email = $"{user.UserCode}@gmail.com";
                user.UserName = $"{user.UserCode}@gmail.com";
                user.NormalizedEmail = $"{user.UserCode}@gmail.com";
                user.NormalizedUserName = $"{user.UserCode}@gmail.com";
                _userService.Update(user);
            }
            if(await _userService.SaveAllChange())
            {
                return Ok("thành công");
            }
            return BadRequest("thất bại");
        }
    }
}
