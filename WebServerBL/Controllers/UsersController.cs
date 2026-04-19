using AutoMapper;
using Azure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using OfficeOpenXml;
using System.Globalization;
using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Extensions;
using WebServerBL.Helpers;
using WebServerBL.Services;
using WebServerBL.Services.IServices;

namespace WebServerBL.Controllers
{
    [EnableRateLimiting("api")]
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IAuthService _authService;

        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;
        protected ResponseDto _responseDto;
        private readonly UserManager<ApplicationUser> _userManager;

        public UsersController(IUserService userService, IMapper mapper, UserManager<ApplicationUser> userManager, IFileService fileService, IAuthService authService)
        {
            _userService = userService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _userManager = userManager;
            _fileService = fileService;
            _authService = authService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] UserParams userParams)
        {
            var result = await _userService.GetAll(userParams);
            Response.AddPaginationHeader(new PaginationHeader(result.CurrentPage, result.PageSize, result.TotalCount, result.TotalPages));
            foreach(var item in result)
            {
                var user = await _userService.GetUserById(item.Id);
                item.Roles = await _userManager.GetRolesAsync(user!);
            }
            _responseDto.Result = result;
            return Ok(_responseDto);
        }

        [HttpGet("list-users")]
        public async Task<IActionResult> GetUser([FromQuery] UserParams userParams)
        {
            var result = await _userService.GetUsers();
            if(userParams.Code!=null)
            {
                result = result.Where(x => x.UserCode.Contains(userParams.Code)).ToList();
            }
            if (userParams.FullName != null)
            {
                result = result.Where(x => x.FullName.Contains(userParams.FullName)).ToList();
            }

            foreach (var item in result)
            {
                var user = await _userService.GetUserById(item.Id);
                item.Roles = await _userManager.GetRolesAsync(user!);
            }
            _responseDto.Result = result;
            return Ok(_responseDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var result = await _userService.GetUserById(id);
            if (result == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Tài khoản không hợp lệ";
                return NotFound(_responseDto);
            }
            
            var user = _mapper.Map<UserDto>(result);
            user.Roles = await _userManager.GetRolesAsync(result!);
            _responseDto.Result = user;
            return Ok(_responseDto);
        }

        [Authorize]
        [HttpPut("set-seconds/{numberOfSeconds}")]
        public async Task<IActionResult> SetSeconds(int numberOfSeconds)
        {
            var user = await _userService.GetUserById(User.GetUserId());
            if(user == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Tài khoản không hợp lệ";
                return NotFound(_responseDto);
            }
            user.NumberOfSeconds = numberOfSeconds;
            _userService.Update(user);
            if(await _userService.SaveAllChange())
            {
                _responseDto.Message = "Cập nhật thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình cập nhật";
            return BadRequest(_responseDto);
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPut("admin-update")]
        public async Task<IActionResult> AdminUpdate([FromForm] AddUserRequestDto model)
        {
            if (model.Code == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Bạn cần nhập 'User Code'";
                return BadRequest(_responseDto);
            }

            var user = await _userService.GetUserByCode(model.Code);
            if (user == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Tài khoản không tồn tại";
                return BadRequest(_responseDto);
            }

            if (model.FullName != null)
            {
                user.FullName = model.FullName;
            }

            if (model.file != null)
            {
                user.AvatarUrl = _fileService.AddAttachment(model.file);
            }
            _userService.Update(user);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Cập nhật thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình cập nhật";
            return BadRequest(_responseDto);
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File not selected");

            List<object> dataList = new List<object>();
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            List<TrackOutputDto> outputList = new List<TrackOutputDto>();
            string sheetName = "";
            using (var stream = new MemoryStream())
            {
                await file.CopyToAsync(stream);
                using (var package = new ExcelPackage(stream))
                {
                    for (int i = 0; i < 2; i++)
                    {

                        sheetName = package.Workbook.Worksheets[i].Name;
                        ExcelWorksheet worksheet = package.Workbook.Worksheets[i];
                        int rowCount = worksheet.Dimension.Rows;
                        int colCount = worksheet.Dimension.Columns;

                        for (int row = 6; row <= 15; row++)
                        {
                            var rowData = new Dictionary<string, string>();
                            
                            var name = worksheet.Cells[row, 2].Text;
                            var soThe = worksheet.Cells[row, 3].Text;
                            var errorMessage = await _authService.Register(new RegistrationRequestDto
                            {
                                Email = soThe + "@gmail.com",
                                Code = soThe,
                                FullName = name,
                                Password = "Pa$$w0rd",
                                ConfirmPassword = "Pa$$w0rd",
                            });
                            dataList.Add(rowData);
                        }
                    }
                }

            }

            if (await _userService.SaveAllChange())
            {
                _responseDto.Result = outputList;
                _responseDto.Message = "Thanh cong";
                return Ok(_responseDto);
            }

            return Ok(new { dataList, sheetName });
        }
    }
}
