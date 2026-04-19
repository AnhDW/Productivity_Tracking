using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Extensions;
using WebServerBL.Helpers;
using WebServerBL.Services.IServices;

namespace WebServerBL.Controllers
{
    [EnableRateLimiting("api")]
    [Route("api/[controller]")]
    [ApiController]
    public class UserLinesController : ControllerBase
    {
        private readonly IUserLineService _userLineService;
        private readonly IUserService _userService;
        private readonly ILineService _lineService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;
        public UserLinesController(IUserLineService userLineService, IMapper mapper, IUserService userService, ILineService lineService)
        {
            _userLineService = userLineService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _userService = userService;
            _lineService = lineService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] UserLineParams userLineParams)
        {
            var result = await _userLineService.GetAll(userLineParams);

            Response.AddPaginationHeader(new PaginationHeader(result.CurrentPage, result.PageSize, result.TotalCount, result.TotalPages));
            _responseDto.Result = result;
            return Ok(_responseDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _userLineService.Get(id);

            if (result == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }

            _responseDto.Result = result;
            return Ok(_responseDto);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] UserLineDto userLineDto)
        {
            var user = await _userService.GetUserById(userLineDto.UserId);
            var line = await _lineService.Get(userLineDto.LineId);
            if (user == null || line == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = user == null ? "Người dùng không tồn tại" : "Không tìm thấy chuyền";
                return NotFound(_responseDto);
            }
            if(await _userLineService.CheckExists(userLineDto.UserId, userLineDto.LineId))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Tài khoản đã được cấp quyền";
                return BadRequest(_responseDto);
            }
            _userLineService.Add(_mapper.Map<UserLine>(userLineDto));
            if(await _userService.SaveAllChange())
            {
                _responseDto.Message = "Thêm thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình thêm";
            return BadRequest(_responseDto);
        }

        [HttpPost("all-line-for-user/{userCode}")]
        public async Task<IActionResult> AllLineForUser(string userCode)
        {
            var user = await _userService.GetUserByCode(userCode);
            if (user == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Người dùng không tồn tại";
                return NotFound(_responseDto);
            }
            var lines = await _lineService.GetLines();
            foreach (var line in lines)
            {
                if (!await _userLineService.CheckExists(user.Id, line.Id))
                {
                    _userLineService.Add(new UserLine
                    {
                        UserId = user.Id,
                        LineId = line.Id
                    });
                }
            }
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Thêm thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình thêm";
            return BadRequest(_responseDto);
        }

        [HttpPost("all-user-for-line/{lineId}")]
        public async Task<IActionResult> AllUserForLine(int lineId, [FromBody] List<string> userCodes)
        {
            var line = await _lineService.Get(lineId);
            if (line == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Chuyền không tồn tại";
                return NotFound(_responseDto);
            }
            var users = await _userService.GetUsersByCodes(userCodes);
            foreach (var user in users)
            {
                if (!await _userLineService.CheckExists(user.Id, line.Id))
                {
                    _userLineService.Add(new UserLine
                    {
                        UserId = user.Id,
                        LineId = line.Id
                    });
                }
            }
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Thêm thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình thêm";
            return BadRequest(_responseDto);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UserLineDto userLineDto)
        {
            var userLine = await _userLineService.Get(userLineDto.Id);

            if (userLine == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            var user = await _userService.GetUserById(userLineDto.UserId);
            var line = await _lineService.Get(userLineDto.LineId);
            if (user == null || line == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = user == null ? "Người dùng không tồn tại" : "Không tìm thấy chuyền";
                return NotFound(_responseDto);
            }
            if (await _userLineService.CheckExists(userLineDto.UserId, userLineDto.LineId))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Tài khoản đã được cấp quyền";
                return BadRequest(_responseDto);
            }
            _mapper.Map(userLineDto, userLine);
            _userLineService.Update(userLine);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Cập nhật thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình thêm cập nhật";
            return BadRequest(_responseDto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _userLineService.Get(id);

            if (result == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            _userLineService.Delete(result);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Xóa thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình xóa";
            return BadRequest(_responseDto);
        }

        [HttpDelete("remove-user-line/{lineId}/{userId}")]
        public async Task<IActionResult> Delete(int lineId, string userId)
        {
            var result = await _userLineService.Get(lineId, userId);

            if (result == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            _userLineService.Delete(result);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Xóa thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình xóa";
            return BadRequest(_responseDto);
        }
    }
}
