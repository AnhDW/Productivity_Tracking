using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WebServerBL.Dtos;
using WebServerBL.Services.IServices;

namespace WebServerBL.Controllers
{
    [EnableRateLimiting("api")]
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly IRoleService _roleService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;

        public RolesController(IRoleService roleService, IMapper mapper)
        {
            _roleService = roleService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _roleService.GetAll();

            _responseDto.Result = result;
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var result =  await _roleService.Get(id);
            if(result == null)
            {
                _responseDto.Message = "Not found";
                _responseDto.IsSuccess = false;
                return NotFound(_responseDto);
            }

            _responseDto.Result = result;
            return Ok(result);
        }
    }
}
