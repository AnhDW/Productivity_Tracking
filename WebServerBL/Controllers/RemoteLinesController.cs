using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Services.IServices;

namespace WebServerBL.Controllers
{
    [EnableRateLimiting("api")]
    [Route("api/[controller]")]
    [ApiController]
    public class RemoteLinesController : ControllerBase
    {
        private readonly IRemoteLineService _remoteLineService;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;

        public RemoteLinesController(IRemoteLineService remoteLineService, IMapper mapper, IUserService userService)
        {
            _remoteLineService = remoteLineService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _responseDto.Result = await _remoteLineService.GetAll();
            return Ok(_responseDto);
        }

        [HttpGet("{ip}")]
        public async Task<IActionResult> Get(string ip)
        {
            var result = await _remoteLineService.Get(ip);
            if (result == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            _responseDto.Result = result;
            return Ok(_responseDto);
        }

        [HttpGet("status/{ip}")]
        public async Task<IActionResult> GetStatus(string ip)
        {
            _responseDto.Result = await _remoteLineService.GetStatus(ip);
            return Ok(_responseDto);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] RemoteLine remoteLine)
        {
            var result = await _remoteLineService.Get(remoteLine.Ip);
            if (result != null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Ip is existed";
                return BadRequest(_responseDto);
            }
            _remoteLineService.Add(remoteLine);
            if(await _userService.SaveAllChange())
            {
                _responseDto.Message = "Successful";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error";
            return BadRequest(_responseDto);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] RemoteLine remoteLine)
        {
            var result = await _remoteLineService.Get(remoteLine.Ip);
            if (result == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            result.Name = remoteLine.Name;
            result.Status = remoteLine.Status;
            _remoteLineService.Update(result);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Successful";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error";
            return BadRequest(_responseDto);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete([FromBody] RemoteLine remoteLine)
        {
            var result = await _remoteLineService.Get(remoteLine.Ip);
            if (result == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            _remoteLineService.Delete(result);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Successful";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Error";
            return BadRequest(_responseDto);
        }
    }
}
