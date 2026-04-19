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
    public class ClustersController : ControllerBase
    {
        private readonly IClusterService _clusterService;
        private readonly ILineService _lineService;
        private readonly IUserService _userService;
        private readonly ILightBoxService _lightBoxService;
        private readonly ITrackOutputService _trackOutputService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;

        public ClustersController(IClusterService clusterService, IMapper mapper, IUserService userService, ILineService lineService, ILightBoxService lightBoxService, ITrackOutputService trackOutputService)
        {
            _clusterService = clusterService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _userService = userService;
            _lineService = lineService;
            _lightBoxService = lightBoxService;
            _trackOutputService = trackOutputService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] ClusterParams clusterParams)
        {
            var result = await _clusterService.GetAll(clusterParams);
            Response.AddPaginationHeader(new PaginationHeader(result.CurrentPage, result.PageSize, result.TotalCount, result.TotalPages));
            _responseDto.Result = result;
            return Ok(_responseDto);
        }

        [HttpGet("clusters/{lineId}")]
        public async Task<IActionResult> Clusters(int lineId)
        {
            var result = await _clusterService.GetClusters(lineId);

            result.Add(new Cluster { 
                Id = 0,
                SerialNumber = 0,
                LineId = lineId,
                ClusterCode = $"C{lineId}0",
                Name = "Select All"
            });
            _responseDto.Result = _mapper.Map<List<ClusterDto>>(result.OrderBy(x => x.SerialNumber));
            return Ok(_responseDto);
        }

        [HttpGet("get-clusters/{lineId}")]
        public async Task<IActionResult> GetClusters(int lineId)
        {
            var result = await _clusterService.GetClusters(lineId);
            _responseDto.Result = _mapper.Map<List<ClusterDto>>(result.OrderBy(x => x.SerialNumber));
            return Ok(_responseDto);
        }

        [HttpGet("clusters-in-line/{lineId}/{date}")]
        public async Task<IActionResult> GetClustersInLine(int lineId, DateTime date)
        {
            var result = await _clusterService.GetClusters(lineId);
            foreach(var item in result)
            {
                if(await _trackOutputService.CheckClusterExists(item.Id, date))
                {
                    result = result.Where(x=>x.Id != item.Id).ToList();
                }
            }
            _responseDto.Result = _mapper.Map<List<ClusterDto>>(result.OrderBy(x => x.SerialNumber));
            return Ok(_responseDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _clusterService.Get(id);
            if (result == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }

            _responseDto.Result = _mapper.Map<ClusterDto>(result);
            return Ok(_responseDto);
        }

        [HttpGet("cluster-by-light-box/{deviceIp}")]
        public async Task<IActionResult> Get(string deviceIp)
        {
            var lightBox = await _lightBoxService.Get(deviceIp);
            if(lightBox == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            Cluster cluster;
            if (lightBox.ClusterId != null)
            {
                cluster = await _clusterService.Get(lightBox.ClusterId ?? -1);
            }
            else
            {
                cluster = await _clusterService.GetByLightBox(deviceIp);
            }
            if (cluster == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }

            _responseDto.Result = _mapper.Map<ClusterDto>(cluster);
            return Ok(_responseDto);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] ClusterDto clusterDto)
        {
            var line = await _lineService.Get(clusterDto.LineId);
            if (line == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Không tìm thấy chuyền";
                return NotFound(_responseDto);
            }

            if (await _clusterService.CheckClusterCode(clusterDto.ClusterCode) || await _clusterService.CheckClusterName(clusterDto.LineId, clusterDto.Name))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Mã cụm hoặc tên cụm đã tồn tại";
                return NotFound(_responseDto);
            }

            _clusterService.Add(_mapper.Map<Cluster>(clusterDto));
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Thêm thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình thêm";
            return BadRequest(_responseDto);
        }

        //[HttpPut("all")]
        //public async Task<IActionResult> AddAll()
        //{
        //    var clusters = await _clusterService.GetClusters();
        //    int i = 49;
        //    foreach (var cluster in clusters)
        //    {
        //        cluster.LightBoxIp = $"192.168.68.{i+=1}";
        //        _clusterService.Update(cluster);
        //    }
        //    if (await _userService.SaveAllChange())
        //    {
        //        _responseDto.Message = "Thay đổi thành công";
        //        return Ok(_responseDto);
        //    }
        //    return Ok(_responseDto);
        //}

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] ClusterDto clusterDto)
        {
            var lineTask = _lineService.Get(clusterDto.LineId);
            var clusterTask = _clusterService.Get(clusterDto.Id);
            await Task.WhenAll(lineTask, clusterTask);

            var line = await lineTask;
            var cluster = await clusterTask;

            if (line == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Không tìm thấy chuyền";
                return NotFound(_responseDto);
            }
            
            if(cluster == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Cụm không tồn tại";
                return NotFound(_responseDto);
            }
            bool isSerialNumberExists = await _clusterService.CheckClusterCode(clusterDto.ClusterCode) && clusterDto.ClusterCode != cluster.ClusterCode;
            bool isNameExists = await _clusterService.CheckClusterName(clusterDto.LineId, clusterDto.Name) && clusterDto.Name != cluster.Name;
            if (isSerialNumberExists || isNameExists)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Mã cụm hoặc tên cụm đã tồn tại";
                return NotFound(_responseDto);
            }
            if (clusterDto.EnglishName != null)
            {
                cluster.EnglishName = clusterDto.EnglishName;
            }
            _mapper.Map(clusterDto, cluster);
            _clusterService.Update(cluster);
            if (await _userService.SaveAllChange())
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
            var cluster = await _clusterService.Get(id);
            if (cluster == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Cụm không tồn tại";
                return NotFound(_responseDto);
            }

            _clusterService.Delete(cluster);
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
