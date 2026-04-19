using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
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
    public class EnterprisesController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IEnterpriseService _enterpriseService;
        private readonly IUserLineService _userLineService;
        private readonly ILineService _lineService;
        private IMapper _mapper;
        protected ResponseDto _responseDto;

        public EnterprisesController(IUserService userService, IEnterpriseService enterpriseService, IMapper mapper, IUserLineService userLineService, ILineService lineService)
        {
            _userService = userService;
            _enterpriseService = enterpriseService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _userLineService = userLineService;
            _lineService = lineService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] EnterpriseParams enterpriseParams)
        {
            var result = await _enterpriseService.GetAll(enterpriseParams);

            Response.AddPaginationHeader(new PaginationHeader(
                result.CurrentPage,
                result.PageSize,
                result.TotalCount,
                result.TotalPages));

            _responseDto.Result = result;
            return Ok(_responseDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var enterprise = await _enterpriseService.GetById(id);
            if (enterprise == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Enterprise not found";
                return NotFound(_responseDto);
            }
            _responseDto.Result = _mapper.Map<EnterpriseDto>(enterprise);
            return Ok(_responseDto);
        }

        [Authorize]
        [HttpGet("get-by-user")]
        public async Task<IActionResult> GetByUser()
        {
            var userId = User.GetUserId();
            //var userId = "005ce26f-bee5-446c-830b-c5a4e072734e";
            var lineIds = await _userLineService.GetLineIdsByUser(userId);
            var line = await _lineService.GetLines(lineIds);
            var enterpriseIds = line.Where(x => x.EnterpriseId.HasValue).Select(x => x.EnterpriseId.Value).Distinct().ToList();
            var enterprises = await _enterpriseService.GetEnterprisesByIds(enterpriseIds);
            enterprises.Insert(0, new Enterprise
            {
                Id = 0,
                Code = "X00",
                Name = "Select All"
            });
            _responseDto.Result = _mapper.Map<List<EnterpriseDto>>(enterprises);
            return Ok(_responseDto);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] EnterpriseDto enterpriseDto)
        {
            var enterprise = _mapper.Map<Enterprise>(enterpriseDto);
            _enterpriseService.Add(enterprise);

            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Thêm thành công";
                return Ok(_responseDto);
            }
            _responseDto.Message = "Lỗi trong quá trình thêm";
            return BadRequest(_responseDto);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] EnterpriseDto enterpriseDto)
        {
            var enterprise = await _enterpriseService.GetById(enterpriseDto.Id);
            if (enterprise == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Enterprise not found";
                return NotFound(_responseDto);
            }
            _mapper.Map(enterpriseDto, enterprise);
            _enterpriseService.Update(enterprise);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Cập nhật thành công";
                return Ok(_responseDto);
            }
            _responseDto.Message = "Lỗi trong quá trình cập nhật";
            return BadRequest(_responseDto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var enterprise = await _enterpriseService.GetById(id);
            if (enterprise == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Enterprise not found";
                return NotFound(_responseDto);
            }
            _enterpriseService.Delete(enterprise);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Xóa thành công";
                return Ok(_responseDto);
            }
            _responseDto.Message = "Lỗi trong quá trình xóa";
            return BadRequest(_responseDto);
        }
    }
}
