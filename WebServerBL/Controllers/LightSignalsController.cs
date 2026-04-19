using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Services;
using WebServerBL.Services.IServices;

namespace WebServerBL.Controllers
{
    [EnableRateLimiting("api")]
    [Route("api/[controller]")]
    [ApiController]
    public class LightSignalsController : ControllerBase
    {
        private readonly ILightSignalService _lightSignalService;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;

        public LightSignalsController(ILightSignalService lightSignalService, IMapper mapper, IUserService userService)
        {
            _lightSignalService = lightSignalService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _lightSignalService.GetAll();

            _responseDto.Result = _mapper.Map<List<LightSignalDto>>(result);
            return Ok(_responseDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _lightSignalService.Get(id);
            if (result == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            _responseDto.Result = _mapper.Map<LightSignalDto>(result);
            return Ok(_responseDto);
        }

        [HttpPost]
        public async Task<IActionResult> Add(LightSignalDto lightSignalDto)
        {
            if (await _lightSignalService.CheckLightSignal(lightSignalDto.Id))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Tín hiệu đã tồn tại";
                return BadRequest(_responseDto);
            }

            _lightSignalService.Add(_mapper.Map<LightSignal>(lightSignalDto));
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
        public async Task<IActionResult> Update(LightSignalDto lightSignalDto)
        {
            var lightSignal = await _lightSignalService.Get(lightSignalDto.Id);
            if (lightSignal == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Thiết bị không tồn tại";
                return NotFound(_responseDto);
            }

            _mapper.Map(lightSignalDto, lightSignal);
            _lightSignalService.Update(lightSignal);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Cập nhật thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình cập nhật";
            return BadRequest(_responseDto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var lightSignal = await _lightSignalService.Get(id);
            if (lightSignal == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Thiết bị không tồn tại";
                return NotFound(_responseDto);
            }

            _lightSignalService.Delete(lightSignal);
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
