using AutoMapper;
using Microsoft.AspNetCore.Authorization;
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
    public class FeedbacksController : ControllerBase
    {
        private readonly IFeedbackService _feedbackService;
        private readonly IUserService _userService;
        private readonly ITrackOutputService _trackOutputService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;
        public FeedbacksController(IFeedbackService feedbackService, IUserService userService, ITrackOutputService trackOutputService, IMapper mapper)
        {
            _feedbackService = feedbackService;
            _userService = userService;
            _trackOutputService = trackOutputService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] FeedbackParams feedbackParams)
        {
            var result = await _feedbackService.GetAll(feedbackParams);
            Response.AddPaginationHeader(new PaginationHeader(result.CurrentPage, result.PageSize, result.TotalCount, result.TotalPages));
            _responseDto.Result = result;
            return Ok(_responseDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            var result = await _feedbackService.Get(id);
            if (result == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }

            _responseDto.Result = result;
            return Ok(_responseDto);
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Add([FromForm] FeedbackDto feedbackDto)
        {
            var user = await _userService.GetUserById(User.GetUserId());
            var trackOutput = await _trackOutputService.Get(feedbackDto.TrackOutputId);
            if (trackOutput == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            _feedbackService.Add(_mapper.Map<Feedback>(feedbackDto));
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Thêm thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình thêm";
            return BadRequest(_responseDto);
        }
        [Authorize]
        [HttpPut]
        public async Task<IActionResult> Update([FromForm] FeedbackDto feedbackDto)
        {
            var feedback = await _feedbackService.Get(feedbackDto.Id);
            if (feedback == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            
            if (User.GetUserId() != feedback.UserId)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Bạn không có quyền chỉnh sửa";
                return BadRequest(_responseDto);
            }

            _mapper.Map(feedbackDto, feedback);
            _feedbackService.Update(feedback);

            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Cập nhật thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình cập nhật";
            return BadRequest(_responseDto);
        }
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var feedback = await _feedbackService.Get(id);
            if (feedback == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }

            if (User.GetUserId() != feedback.UserId)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Bạn không có quyền chỉnh sửa";
                return BadRequest(_responseDto);
            }

            _feedbackService.Delete(feedback);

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
