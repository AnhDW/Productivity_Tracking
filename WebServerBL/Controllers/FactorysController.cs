using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.Tasks;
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
    public class FactorysController : ControllerBase
    {
        private readonly IFactoryService _factoryService;
        private readonly IUserService _userService;
        private readonly IUserLineService _userLineService;
        private readonly ILineService _lineService;
        private readonly IEnterpriseService _enterpriseService;
        private readonly IMapper _mapper;
        protected ResponseDto _response;

        public FactorysController(IFactoryService factoryService, IUserService userService, IMapper mapper, IUserLineService userLineService, ILineService lineService, IEnterpriseService enterpriseService)
        {
            _factoryService = factoryService;
            _userService = userService;
            _mapper = mapper;
            _response = new ResponseDto();
            _userLineService = userLineService;
            _lineService = lineService;
            _enterpriseService = enterpriseService;
        }

        [HttpGet]
        public async Task<ActionResult> GetAll([FromQuery] FactoryParams factoryParams)
        {
            var factorys = await _factoryService.GetAll(factoryParams);
            Response.AddPaginationHeader(new PaginationHeader(factorys.CurrentPage, factorys.PageSize, factorys.TotalCount, factorys.TotalPages));
            _response.Result = factorys;
            return Ok(_response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(int id)
        {
            var factory = await _factoryService.GetById(id);
            if (factory == null)
            {
                _response.IsSuccess = false;
                _response.Message = "Factory not found.";
                return NotFound(_response);
            }

            _response.Result = factory;
            return Ok(_response);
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
            var factories = await _factoryService.GetFactoriesByIds(enterpriseIds);
            factories.Insert(0, new Factory
            {
                Id = 0,
                Code = "F00",
                Name = "Công ty"
            });
            _response.Result = _mapper.Map<List<FactoryDto>>(factories);
            return Ok(_response);
        }

        [HttpPost]
        public async Task<ActionResult> Add(FactoryDto factoryDto)
        {
            if(await _factoryService.CheckFactoryCode(factoryDto.Code))
            {
                _response.IsSuccess = false;
                _response.Message = "Mã của nhà máy đã tồn tại";
                return BadRequest(_response);
            }
            if (await _factoryService.CheckFactoryName(factoryDto.Name))
            {
                _response.IsSuccess = false;
                _response.Message = "Tên của nhà máy đã tồn tại";
                return BadRequest(_response);
            }
            var factory = _mapper.Map<Factory>(factoryDto);
            _factoryService.Add(factory);
            if(await _userService.SaveAllChange())
            {
                _response.Message = "Tạo thành công";
                return Ok(_response);
            }

            _response.IsSuccess = false;
            _response.Message = "Lỗi trong quá trình tạo";
            return BadRequest(_response);
        }
        
        [HttpPut]
        public async Task<ActionResult> Update(FactoryDto factoryDto)
        {
            var factory = await _factoryService.GetById(factoryDto.Id);
            if (factory == null)
            {
                _response.IsSuccess = false;
                _response.Message = "Factory not found.";
                return NotFound(_response);
            }

            bool isCodeExists = await _factoryService.CheckFactoryCode(factoryDto.Code) && factoryDto.Code != factory.Code;
            bool isNameExists = await _factoryService.CheckFactoryName(factoryDto.Name) && factoryDto.Name != factory.Name;
            if (isCodeExists || isNameExists)
            {
                _response.IsSuccess = false;
                _response.Message = "Mã hoặc tên của nhà máy đã tồn tại";
                return BadRequest(_response);
            }

            _factoryService.Update(_mapper.Map(factoryDto, factory));
            if(await _userService.SaveAllChange())
            {
                _response.Message = "Cập nhật thành công";
                return Ok(_response);
            }

            _response.IsSuccess = false;
            _response.Message = "Lỗi trong quá trình cập nhật";
            return BadRequest(_response);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var factory = await _factoryService.GetById(id);
            if (factory == null)
            {
                _response.IsSuccess = false;
                _response.Message = "Factory not found.";
                return NotFound(_response);
            }
            _factoryService.Delete(factory);
            if (await _userService.SaveAllChange())
            {
                _response.Message = "Xóa thành công";
                return Ok(_response);
            }
            _response.IsSuccess = false;
            _response.Message = "Lỗi trong quá trình xóa";
            return BadRequest(_response);
        }
    }
}
