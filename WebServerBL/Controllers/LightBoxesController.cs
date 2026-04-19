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
    public class LightBoxesController : ControllerBase
    {
        private readonly ILightBoxService _lightBoxService;
        private readonly IRecordLightSignalService _recordLightSignalService;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;
        private readonly ILightSignalService _lightSignalService;
        public LightBoxesController(ILightBoxService lightBoxService, IMapper mapper, IUserService userService, ILightSignalService lightSignalService, IRecordLightSignalService recordLightSignalService)
        {
            _lightBoxService = lightBoxService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _userService = userService;
            _lightSignalService = lightSignalService;
            _recordLightSignalService = recordLightSignalService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _lightBoxService.GetAll();

            _responseDto.Result = _mapper.Map<List<LightBoxDto>>(result);
            return Ok(_responseDto);
        }

        [HttpGet("light-boxes")]
        public async Task<IActionResult> GetAll([FromQuery] LightBoxParams lightBoxParams)
        {
            var result = await _lightBoxService.GetAll(lightBoxParams);

            Response.AddPaginationHeader(new PaginationHeader(result.CurrentPage, result.PageSize, result.TotalCount, result.TotalPages));
            foreach (var item in result)
            {
                item.IsActive = await _recordLightSignalService.CheckActiveByDevice(item.IpDevice);
            }
            _responseDto.Result = result;
            return Ok(_responseDto);
        }

        [HttpGet("{deviceIp}")]
        public async Task<IActionResult> Get(string deviceIp)
        {
            var result = await _lightBoxService.Get(deviceIp);
            if (result == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            _responseDto.Result = _mapper.Map<LightBoxDto>(result);
            return Ok(_responseDto);
        }
        
        [HttpPost]
        public async Task<IActionResult> Add(LightBoxDto lightBoxDto)
        {
            if(await _lightBoxService.CheckLightBox(lightBoxDto.IpDevice))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Ip đã được dùng cho một thiết bị có sẵn";
                return BadRequest(_responseDto);
            }

            _lightBoxService.Add(_mapper.Map<LightBox>(lightBoxDto));
            if(await _userService.SaveAllChange())
            {
                _responseDto.Message = "Thêm thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình thêm";
            return BadRequest(_responseDto);
        }

        [HttpPut]
        public async Task<IActionResult> Update(LightBoxDto lightBoxDto)
        {
            var lightBox = await _lightBoxService.Get(lightBoxDto.IpDevice);
            if(lightBox == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Thiết bị không tồn tại";
                return NotFound(_responseDto);
            }

            _mapper.Map(lightBoxDto, lightBox);
            _lightBoxService.Update(lightBox);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Cập nhật thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình cập nhật";
            return BadRequest(_responseDto);
        }

        [HttpDelete("{deviceIp}")]
        public async Task<IActionResult> Delete(string deviceIp)
        {
            var lightBox = await _lightBoxService.Get(deviceIp);
            if (lightBox == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Thiết bị không tồn tại";
                return NotFound(_responseDto);
            }

            _lightBoxService.Delete(lightBox);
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
