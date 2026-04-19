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
    public class WorkersController : ControllerBase
    {
        private readonly IWorkerService _workerService;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;

        public WorkersController(IWorkerService workerService, IMapper mapper, IUserService userService)
        {
            _workerService = workerService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _userService = userService;
        }

        [HttpGet("list-workers")]
        public async Task<IActionResult> GetAll([FromQuery] string? code, [FromQuery] string? fullName)
        {
            var result = await _workerService.GetAllAsync();
            
            if (code != null)
            {
                result = result.Where(x => x.Code.Contains(code)).ToList();
            }
            
            if (fullName != null)
            {
                result = result.Where(x => x.FullName.Contains(fullName)).ToList();
            }
            
            _responseDto.Result = result;
            return Ok(_responseDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _workerService.GetAsync(id);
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
        public async Task<IActionResult> Add([FromBody] WorkerDto workerDto)
        {
            _workerService.Add(_mapper.Map<Worker>(workerDto));
            if(await _userService.SaveAllChange())
            {
                _responseDto.IsSuccess = true;
                _responseDto.Message = "Thêm thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình thêm";
            return BadRequest(_responseDto);
        }

        [HttpPost("add-list")]
        public async Task<IActionResult> AddList([FromBody] List<RegisterUserDto> registerUserDtos)
        {
            foreach(var user in registerUserDtos)
            {
                if (await _workerService.CheckCode(user.Code)) continue;
                _workerService.Add(new Worker
                {
                    Code = user.Code,
                    FullName = user.FullName
                });
            }
            if (await _userService.SaveAllChange())
            {
                _responseDto.IsSuccess = true;
                _responseDto.Message = "Thêm thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình thêm";
            return BadRequest(_responseDto);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] WorkerDto workerDto)
        {
            var worker = await _workerService.GetAsync(workerDto.Id);
            if (worker == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }

            _mapper.Map(workerDto, worker);
            _workerService.Update(worker);
            if (await _userService.SaveAllChange())
            {
                _responseDto.IsSuccess = true;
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
            var worker = await _workerService.GetAsync(id);
            if (worker == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }

            _workerService.Delete(worker);
            if (await _userService.SaveAllChange())
            {
                _responseDto.IsSuccess = true;
                _responseDto.Message = "Xóa thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình xóa";
            return BadRequest(_responseDto);
        }
    }
}
