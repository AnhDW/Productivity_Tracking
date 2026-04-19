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
    public class LinesController : ControllerBase
    {
        private readonly ILineService _lineService;
        private readonly IClusterService _clusterService;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        private readonly IUserLineService _userLineService;
        protected ResponseDto _responseDto;

        public LinesController(ILineService lineService, IMapper mapper, IUserService userService, IClusterService clusterService, IUserLineService userLineService)
        {
            _lineService = lineService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _userService = userService;
            _clusterService = clusterService;
            _userLineService = userLineService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] LineParams lineParams)
        {
            var result = await _lineService.GetAll(lineParams);
            Response.AddPaginationHeader(new PaginationHeader(result.CurrentPage, result.PageSize, result.TotalCount, result.TotalPages));
            foreach (var item in result)
            {
                item.NumberOfClusters = await _clusterService.NumberOfClustersInLine(item.Id);
            }
            _responseDto.Result = result;
            return Ok(_responseDto);
        }

        [HttpGet("get-by-lineIds")]
        public async Task<IActionResult> GetAll([FromQuery] List<int> lineIds)
        {
            var result = await _lineService.GetLines(lineIds);
            
            _responseDto.Result = result;
            return Ok(_responseDto);
        }

        [Authorize]
        [HttpGet("lines")]
        public async Task<IActionResult> GetLines([FromQuery] LineOptionsParams lineOptionsParams)
        {
            var user = await _userService.GetUserById(User.GetUserId());
            var lineIds = await _userLineService.GetLineIdsByUser(user.Id);
            var result = await _lineService.GetLines(lineIds);
            if (lineOptionsParams.EnterpriseId != null && lineOptionsParams.EnterpriseId != 0)
            {
                result = result.Where(x=>x.EnterpriseId==lineOptionsParams.EnterpriseId).ToList();
            }
            result.Add(new Line
            {
                Id = 0,
                SerialNumber = 0,
                Name = "Select All"
            });
            var lineDto = _mapper.Map<List<LineDto>>(result.OrderBy(x => x.SerialNumber));
            foreach (var item in lineDto)
            {
                if (lineOptionsParams.Language == "en" && item.EnglishName!=null)
                {
                    item.Name = item.EnglishName;
                }
            }
            _responseDto.Result = lineDto;
            return Ok(_responseDto);
        }

        [Authorize]
        [HttpGet("lines-for-tv")]
        public async Task<IActionResult> GetLinesForTV([FromQuery] GlobalParams globalParams)
        {
            var user = await _userService.GetUserById(User.GetUserId());
            var lineIds = await _userLineService.GetLineIdsByUser(user.Id);
            var result = await _lineService.GetLines();
            result = result.Where(x => lineIds.Contains(x.Id)).ToList();

            var lineDto = _mapper.Map<List<LineDto>>(result.OrderBy(x => x.SerialNumber));
            foreach (var item in lineDto)
            {
                if (globalParams.Language == "en" && item.EnglishName != null)
                {
                    item.Name = item.EnglishName;
                }
            }
            _responseDto.Result = lineDto;
            return Ok(_responseDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _lineService.Get(id);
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
        public async Task<IActionResult> Add([FromBody] LineDto lineDto)
        {
            if(await _lineService.CheckLineCode(lineDto.SerialNumber) || await _lineService.CheckLineName(lineDto.Name, lineDto.EnterpriseId))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Tên chuyền hoặc mã chuyền đã tồn tại";
                return BadRequest(_responseDto);
            }
            var line = _mapper.Map<Line>(lineDto);
            
            for (var i = 1; i <= 3; i++)
            {
                line.Clusters.Add(new Cluster
                {
                    SerialNumber = i,
                    Name = "Cụm 0" + i,
                    ClusterCode = $"{line.SerialNumber}{i}"
                });
            }

            _lineService.Add(line);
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
        public async Task<IActionResult> Update([FromBody] LineDto lineDto)
        {
            var result = await _lineService.Get(lineDto.Id);
            if (result == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            bool isSerialNumberExists = await _lineService.CheckLineCode(lineDto.SerialNumber) && lineDto.SerialNumber != result.SerialNumber;
            bool isNameExists = await _lineService.CheckLineName(lineDto.Name, lineDto.EnterpriseId) && lineDto.Name != result.Name;

            if (isSerialNumberExists || isNameExists)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Tên chuyền hoặc mã chuyền đã tồn tại";
                return BadRequest(_responseDto);
            }
            if (lineDto.EnglishName != null)
            {
                result.EnglishName = lineDto.EnglishName;
            }
            _mapper.Map(lineDto, result);
            _lineService.Update(result);
            if(await _userService.SaveAllChange())
            {
                _responseDto.Message = "Thay đổi thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình thay đổi";
            return BadRequest(_responseDto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _lineService.Get(id);
            if (result == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }

            _lineService.Delete(result);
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
