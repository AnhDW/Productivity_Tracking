using AutoMapper;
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
    public class ClusterDiagramDetailsController : ControllerBase
    {
        private readonly IClusterDiagramDetailService _clusterDiagramDetailService;
        private readonly IClusterDiagramService _clusterDiagramService;
        private readonly IDetailService _detailService;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;

        public ClusterDiagramDetailsController(IClusterDiagramDetailService clusterDiagramDetailService, IMapper mapper, IUserService userService, IClusterDiagramService clusterDiagramService, IDetailService detailService)
        {
            _clusterDiagramDetailService = clusterDiagramDetailService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _userService = userService;
            _clusterDiagramService = clusterDiagramService;
            _detailService = detailService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] ClusterDiagramDetailParams clusterDiagramDetailParams)
        {
            var result = await _clusterDiagramDetailService.GetAll(clusterDiagramDetailParams);
            Response.AddPaginationHeader(new PaginationHeader(result.CurrentPage, result.PageSize, result.TotalCount, result.TotalPages));
            _responseDto.Result = result;
            return Ok(_responseDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            var result = await _clusterDiagramDetailService.Get(id);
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
        public async Task<IActionResult> Add([FromBody] ClusterDiagramDetailDto clusterDiagramDetailDto)
        {
            var clusterDiagram = await _clusterDiagramService.Get(clusterDiagramDetailDto.ClusterDiagramId);
            var detail = await _detailService.Get(clusterDiagramDetailDto.DetailId);
            
            if(clusterDiagram == null || detail == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = clusterDiagram == null ? "Sơ đồ cụm không tồn tại" : "Chi tiết không tồn tại";
                return NotFound(_responseDto);
            }

            _clusterDiagramDetailService.Add(_mapper.Map<ClusterDiagramDetail>(clusterDiagramDetailDto));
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
        public async Task<IActionResult> Update([FromBody] ClusterDiagramDetailDto clusterDiagramDetailDto)
        {
            var clusterDiagram = await _clusterDiagramService.Get(clusterDiagramDetailDto.ClusterDiagramId);
            var detail = await _detailService.Get(clusterDiagramDetailDto.DetailId);

            if (clusterDiagram == null || detail == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = clusterDiagram == null ? "Sơ đồ cụm không tồn tại" : "Chi tiết không tồn tại";
                return NotFound(_responseDto);
            }
            var clusterDiagramDetail = await _clusterDiagramDetailService.Get(clusterDiagramDetailDto.Id);
            if(clusterDiagramDetail == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            _mapper.Map(clusterDiagramDetailDto, clusterDiagramDetail);
            _clusterDiagramDetailService.Update(clusterDiagramDetail);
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
        public async Task<IActionResult> Delete(long id)
        {
            var clusterDiagramDetail = await _clusterDiagramDetailService.Get(id);
            if (clusterDiagramDetail == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            _clusterDiagramDetailService.Delete(clusterDiagramDetail);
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
