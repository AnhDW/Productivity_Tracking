using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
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
    public class ClusterDiagramsController : ControllerBase
    {
        private readonly IClusterDiagramService _clusterDiagramService;
        private readonly IClusterDiagramDetailService _clusterDiagramDetailService;
        private readonly IClusterService _clusterService;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;

        public ClusterDiagramsController(IClusterDiagramService clusterDiagramService, IMapper mapper, IUserService userService, IClusterService clusterService, IClusterDiagramDetailService clusterDiagramDetailService)
        {
            _clusterDiagramService = clusterDiagramService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _userService = userService;
            _clusterService = clusterService;
            _clusterDiagramDetailService = clusterDiagramDetailService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] ClusterDiagramParams clusterDiagramParams)
        {
            var result = await _clusterDiagramService.GetAll(clusterDiagramParams);
            Response.AddPaginationHeader(new PaginationHeader(result.CurrentPage, result.PageSize, result.TotalCount, result.TotalPages));
            _responseDto.Result = result;
            return Ok(_responseDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            var result = await _clusterDiagramService.Get(id);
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
        public async Task<IActionResult> Add([FromBody] ClusterDiagramDto clusterDiagramDto)
        {
            
            if(await _clusterDiagramService.CheckClusterDiagramName(clusterDiagramDto.ClusterId, clusterDiagramDto.Name))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = $"Tên {clusterDiagramDto.Name} của đã tồn tại trong danh sách sơ đồ cụm";
                return BadRequest(_responseDto);
            }

            _clusterDiagramService.Add(_mapper.Map<ClusterDiagram>(clusterDiagramDto));
            if(await _userService.SaveAllChange())
            {
                _responseDto.Message = "Thêm thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình thêm";
            return BadRequest(_responseDto);
        }

        [HttpPost("all")]
        public async Task<IActionResult> AddAll([FromBody] List<CreateClusterDiagramForDayDto> createClusterDiagramForDays)
        {
            foreach (var createClusterDiagramForDay in createClusterDiagramForDays)
            {
                var cluster = await _clusterService.Get(createClusterDiagramForDay.ClusterId);
                var name = $"CD_{cluster.ClusterCode}";
                if (await _clusterDiagramService.CheckClusterDiagramName(cluster.Id, name))
                {
                    _responseDto.IsSuccess = false;
                    _responseDto.Message = $"Tên {name} đã tồn tại trong danh sách sơ đồ cụm";
                    return BadRequest(_responseDto);
                }

                var clusterDiagram = new ClusterDiagram
                {
                    ClusterId = cluster.Id,
                    Name = name,
                    IsChoose = true
                };
                int i = 0;
                foreach(var detailId in createClusterDiagramForDay.DetailIds)
                {
                    clusterDiagram.ClusterDiagramDetails.Add(new ClusterDiagramDetail { 
                        ClusterDiagramId = clusterDiagram.Id, 
                        DetailId = detailId,
                        SerialNumber = i+=1,
                    });
                }
                _clusterDiagramService.Add(clusterDiagram);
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
        public async Task<IActionResult> Update([FromBody] ClusterDiagramDto clusterDiagramDto)
        {
            var cluterDiagram = await _clusterDiagramService.Get(clusterDiagramDto.Id);
            if (cluterDiagram == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            if (await _clusterDiagramService.CheckClusterDiagramName(clusterDiagramDto.ClusterId, clusterDiagramDto.Name))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = $"Tên {clusterDiagramDto.Name} của đã tồn tại trong danh sách sơ đồ cụm";
                return BadRequest(_responseDto);
            }

            _mapper.Map(clusterDiagramDto, cluterDiagram);
            _clusterDiagramService.Update(cluterDiagram);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Thêm thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình thêm";
            return BadRequest(_responseDto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var cluterDiagram = await _clusterDiagramService.Get(id);
            if (cluterDiagram == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }

            _clusterDiagramService.Delete(cluterDiagram);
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
