using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.SignalR;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Threading.Tasks;
using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.HubServices.IHubServices;
using WebServerBL.Services;
using WebServerBL.Services.IServices;
using WebServerBL.SignalR;

namespace WebServerBL.Controllers
{
    [EnableRateLimiting("api")]
    [Route("api/[controller]")]
    [ApiController]
    public class RecordLightSignalsController : ControllerBase
    {
        private readonly IRecordLightSignalService _recordLightSignalService;
        private readonly ILightsSignalsHistoryService _lightsSignalsHistoryService;
        private readonly ILightBoxService _lightBoxService;
        private readonly ILightSignalService _lightSignalService;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        private readonly IClusterService _clusterService;
        private readonly ILineService _lineService;
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly INotificationHubService _notificationHubService;
        protected ResponseDto _responseDto;

        public RecordLightSignalsController(IRecordLightSignalService recordLightSignalService, IMapper mapper, IUserService userService, ILightSignalService lightSignalService, ILightBoxService lightBoxService = null, ILightsSignalsHistoryService lightsSignalsHistoryService = null, IHubContext<NotificationHub> hubContext = null, IClusterService clusterService = null, ILineService lineService = null, INotificationHubService notificationHubService = null)
        {
            _recordLightSignalService = recordLightSignalService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _userService = userService;
            _lightSignalService = lightSignalService;
            _lightBoxService = lightBoxService;
            _lightsSignalsHistoryService = lightsSignalsHistoryService;
            _hubContext = hubContext;
            _clusterService = clusterService;
            _lineService = lineService;
            _notificationHubService = notificationHubService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _recordLightSignalService.GetAll();
            _responseDto.Result = _mapper.Map<List<RecordLightSignalDto>>(result);
            return Ok(_responseDto);
        }
        [HttpGet("all-light")]
        public async Task<IActionResult> GetAllLight()
        {
            var lightBoxes = await _lightBoxService.GetAllDisplay();

            foreach (var lightBox in lightBoxes)
            {
                var recordLightSignalDisplay = new List<RecordLightSignalDisplayDto>();
                var recordLightSignals = await _recordLightSignalService.GetAll(lightBox.IpDevice);
                var cluster = await _clusterService.GetByLightBoxAsync(lightBox.IpDevice);
                if (cluster != null)
                {

                    var line = await _lineService.Get(cluster.LineId);
                    foreach (var recordLightSignal in recordLightSignals)
                    {
                        var lightSignal = await _lightSignalService.GetAsync(recordLightSignal.LightSignalId);
                        recordLightSignalDisplay.Add(new RecordLightSignalDisplayDto
                        {
                            DeviceIp = recordLightSignal.DeviceIp,
                            LightSignalId = lightSignal.Id,
                            ActionName = lightSignal.ActionName,
                            ColorName = lightSignal.ColorName,
                            IsLight = recordLightSignal.IsLight,
                            CreateTime = recordLightSignal.CreateTime
                        });
                    }
                    lightBox.LineSerialNumber = line.SerialNumber;
                    lightBox.ClusterSerialNumber = cluster.SerialNumber;
                    lightBox.LineName = line.Name;
                    lightBox.ClusterName = cluster.Name;
                    lightBox.RecordLightSignalDisplay = recordLightSignalDisplay.OrderBy(x => x.LightSignalId).ToList();
                }
            }

            _responseDto.Result = lightBoxes.OrderBy(x => x.LineSerialNumber).ThenBy(x => x.ClusterSerialNumber);
            return Ok(_responseDto);
        }
        
        [HttpGet("is-light")]
        public async Task<IActionResult> GetIsLight()
        {
            var result = await _recordLightSignalService.GetLedOn();
            _responseDto.Result = _mapper.Map<List<RecordLightSignalDto>>(result);
            return Ok(_responseDto);
        }
        
        [HttpGet("is-light-not-sound")]
        public async Task<IActionResult> GetIsLightNotSound()
        {
            var result = await _recordLightSignalService.GetLedOnNotSound();
            _responseDto.Result = _mapper.Map<List<RecordLightSignalDto>>(result);
            return Ok(_responseDto);
        }

        [HttpGet("check-is-light")]
        public async Task<IActionResult> CheckIsLight()
        {
            if(await _recordLightSignalService.CheckLedOn())
            {
                _responseDto.Result = true;
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Result = false;
            return BadRequest(_responseDto);
        }

        [HttpGet("is-light/{deviceIp}/{color}")]
        public async Task<IActionResult> CheckIsLightByColor(string deviceIp, string color)
        {
            var lightSignal = await _lightSignalService.GetByColor(color);

            _responseDto.Result = await _recordLightSignalService.CheckLedOn(deviceIp, lightSignal.Id);
            return Ok(_responseDto);
        }

        [HttpGet("check-is-light-by-color/{color}")]
        public async Task<IActionResult> CheckIsLightByColor(string color)
        {
            var lightSignal = await _lightSignalService.GetByColor(color);
            _responseDto.Result = true;
            if(await _recordLightSignalService.CheckLedOffByColor(lightSignal.Id))
            {
                _responseDto.Result = false;
            }
            return Ok(_responseDto);
        }
        [HttpPut("turn-on-light-by-color/{color}")]
        public async Task<IActionResult> TurnOnLightByColor(string color)
        {
            var lightSignal = await _lightSignalService.GetByColor(color);
            var result = await _recordLightSignalService.GetByColor(lightSignal.Id);

            foreach (var item in result)
            {
                item.IsLight = true;
                _recordLightSignalService.Update(item);
            }

            if (await _userService.SaveAllChange())
            {
                _responseDto.Result = true;
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Result = false;
            return BadRequest(_responseDto);
        }

        [HttpPut("turn-off-light-by-color/{color}")]
        public async Task<IActionResult> TurnOffLightByColor(string color)
        {
            var lightSignal = await _lightSignalService.GetByColor(color);
            var result = await _recordLightSignalService.GetByColor(lightSignal.Id);

            foreach (var item in result)
            {
                item.IsLight = false;
                _recordLightSignalService.Update(item);
            }

            if (await _userService.SaveAllChange())
            {
                _responseDto.Result = true;
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Result = false;
            return BadRequest(_responseDto);
        }

        [HttpPut("turn-off-all-light")]
        public async Task<IActionResult> TurnOffAllLight()
        {
            var result = await _recordLightSignalService.GetAll();

            foreach (var item in result)
            {
                item.IsLight = false;
                _recordLightSignalService.Update(item);
            }

            if (await _userService.SaveAllChange())
            {
                _responseDto.Result = true;
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Result = false;
            return BadRequest(_responseDto);
        }

        [HttpGet("{deviceIp}/{lightSignalId}")]
        public async Task<IActionResult> Get(string deviceIp, int lightSignalId)
        {
            var result = await _recordLightSignalService.Get(deviceIp, lightSignalId);
            if (result == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return BadRequest(_responseDto);
            }

            _responseDto.Result = result;
            return Ok(_responseDto);
        }

        [HttpPost]
        public async Task<IActionResult> Add(RecordLightSignalDto recordLightSignalDto)
        {
            if (await _recordLightSignalService.Check(recordLightSignalDto.DeviceIp, recordLightSignalDto.LightSignalId))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Bản ghi đã tồn tại";
                return BadRequest(_responseDto);
            }
            _recordLightSignalService.Add(_mapper.Map<RecordLightSignal>(recordLightSignalDto));
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Thêm thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình thêm";
            return BadRequest(_responseDto);
        }

        [HttpPost("initial")]
        public async Task<IActionResult> AddAll()
        {
            var lightBoxes = await _lightBoxService.GetAll();
            var lightSignals = await _lightSignalService.GetAll();

            foreach (var lightBox in lightBoxes)
            {
                foreach (var lightSignal in lightSignals)
                {
                    if (!await _recordLightSignalService.Check(lightBox.IpDevice, lightSignal.Id))
                    {
                        _recordLightSignalService.Add(new RecordLightSignal
                        {
                            DeviceIp = lightBox.IpDevice,
                            LightSignalId = lightSignal.Id,
                            IsLight = false,
                            CreateTime = DateTime.Now
                        });
                    }

                }
            }

            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Khởi tạo thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Chưa có ip mới để khởi tạo";
            return BadRequest(_responseDto);
        }

        [HttpPut]
        public async Task<IActionResult> Update(RecordLightSignalDto recordLightSignalDto)
        {
            var recordLightSignal = await _recordLightSignalService.Get(recordLightSignalDto.DeviceIp, recordLightSignalDto.LightSignalId);
            var cluster = await _clusterService.GetByLightBoxAsync(recordLightSignal.DeviceIp);
            var line = await _lineService.Get(cluster.LineId);
            var lightSignal = await _lightSignalService.Get(recordLightSignal.LightSignalId);
            if (recordLightSignal == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return BadRequest(_responseDto);
            }

            _mapper.Map(recordLightSignalDto, recordLightSignal);
            _recordLightSignalService.Update(recordLightSignal);
            if (await _userService.SaveAllChange())
            {
                var message = recordLightSignal.IsLight == true ? $"{line.Name} {cluster.Name} {lightSignal.ActionName} đã bật" : $"{line.Name} {cluster.Name} {lightSignal.ActionName} đã tắt";
                await _notificationHubService.SendNotification(message);
                await _notificationHubService.GetAllLight();
                _responseDto.Message = "Cập nhật thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình cập nhật";
            return BadRequest(_responseDto);
        }

        [HttpPut("all")]
        public async Task<IActionResult> UpdateAll([FromBody] List<RecordLightSignalDto> recordLightSignalDtos)
        {
            foreach (var recordLightSignalDto in recordLightSignalDtos)
            {
                var recordLightSignal = await _recordLightSignalService.Get(recordLightSignalDto.DeviceIp, recordLightSignalDto.LightSignalId);
                if (recordLightSignal == null)
                {
                    _responseDto.IsSuccess = false;
                    _responseDto.Message = "Not found";
                    return BadRequest(_responseDto);
                }
                recordLightSignal.CreateTime = recordLightSignalDto.CreateTime;
                _recordLightSignalService.Update(recordLightSignal);
            }
        
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Cập nhật thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình cập nhật";
            return BadRequest(_responseDto);
        }

        [HttpPut("on-or-off/{deviceIp}/{color}/{isLight}")]
        public async Task<IActionResult> OnOrOffSound(string deviceIp, string color, bool isLight)
        {
            var cluster = await GetClusterByDeviceIp(deviceIp);
            var line = await _lineService.Get(cluster.LineId);
            var lightSignal = await _lightSignalService.GetByColor(color);
            if (lightSignal == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            var recordLightSignal = await _recordLightSignalService.Get(deviceIp, lightSignal.Id);
            if (recordLightSignal == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            recordLightSignal.IsLight = isLight;
            recordLightSignal.IsSound = true;
            recordLightSignal.CreateTime = DateTime.UtcNow;
            _recordLightSignalService.Update(recordLightSignal);
            if (isLight)
            {
                _lightsSignalsHistoryService.Add(new LightsSignalsHistory
                {
                    DeviceIp = deviceIp,
                    LightSignalId = lightSignal.Id,
                    CreateTime = DateTime.UtcNow.AddHours(7),
                });
            }
            else
            {
                var lightSignalHistory = await _lightsSignalsHistoryService.GetLastLightsSignalsHistory(deviceIp, lightSignal.Id);
                if (lightSignalHistory != null)
                {
                    lightSignalHistory.LastTime = DateTime.UtcNow.AddHours(7);
                    _lightsSignalsHistoryService.Update(lightSignalHistory);
                }
            }

            if (await _userService.SaveAllChange())
            {
                var message = recordLightSignal.IsLight == true ? $"{line.Name} {cluster.Name} {lightSignal.ActionName} đã bật" : $"{line.Name} {cluster.Name} {lightSignal.ActionName} đã tắt";
                await _notificationHubService.SendNotification(message);
                await _notificationHubService.GetAllLight();
                _responseDto.Message = isLight == true ? "Bật thành công" : "Tắt thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = isLight == true ? "Lỗi trong quá trình bật" : "Lỗi trong quá trình tắt";
            return BadRequest(_responseDto);
        }

        [HttpPut("on-or-off/{deviceIp}/{isLight}")]
        public async Task<IActionResult> OnOrOffLight(string deviceIp, bool isLight)
        {
            var cluster = await GetClusterByDeviceIp(deviceIp);
            var line = await _lineService.Get(cluster.LineId);
            var lightSignal = await _lightSignalService.GetAll();
            if (lightSignal == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            var recordLightSignals = await _recordLightSignalService.GetByDeviceIp(deviceIp);
            foreach( var recordLightSignal in recordLightSignals)
            {
                recordLightSignal.IsLight = isLight;
                recordLightSignal.IsSound = true;
                recordLightSignal.CreateTime = DateTime.UtcNow;
                _recordLightSignalService.Update(recordLightSignal);
                if (isLight)
                {
                    _lightsSignalsHistoryService.Add(new LightsSignalsHistory
                    {
                        DeviceIp = deviceIp,
                        LightSignalId = recordLightSignal.LightSignalId,
                        CreateTime = DateTime.UtcNow.AddHours(7),
                    });
                }
                else
                {
                    var lightSignalHistory = await _lightsSignalsHistoryService.GetLastLightsSignalsHistory(deviceIp, recordLightSignal.LightSignalId);
                    if (lightSignalHistory != null)
                    {
                        lightSignalHistory.LastTime = DateTime.UtcNow.AddHours(7);
                        _lightsSignalsHistoryService.Update(lightSignalHistory);
                    }
                }
            }

            if (await _userService.SaveAllChange())
            {
                var message = $"Các tín hiệu của {line.Name} {cluster.Name} đã tắt";
                await _notificationHubService.SendNotification(message);
                await _notificationHubService.GetAllLight();
                _responseDto.Message = isLight == true ? "Bật thành công" : "Tắt thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = isLight == true ? "Lỗi trong quá trình bật" : "Lỗi trong quá trình tắt";
            return BadRequest(_responseDto);
        }

        [HttpPut("on-or-off-not-sound/{deviceIp}/{color}/{isLight}")]
        public async Task<IActionResult> OnOrOff(string deviceIp, string color, bool isLight)
        {
            var cluster = await GetClusterByDeviceIp(deviceIp);
            var line = await _lineService.Get(cluster.LineId);
            var lightSignal = await _lightSignalService.GetByColor(color);
            if (lightSignal==null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            var recordLightSignal = await _recordLightSignalService.Get(deviceIp, lightSignal.Id);
            if (recordLightSignal == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            recordLightSignal.IsLight = isLight;
            recordLightSignal.IsSound = false;
            recordLightSignal.CreateTime = DateTime.UtcNow;
            _recordLightSignalService.Update(recordLightSignal);
            if (isLight)
            {
                _lightsSignalsHistoryService.Add(new LightsSignalsHistory
                {
                    DeviceIp = deviceIp,
                    LightSignalId = lightSignal.Id,
                    CreateTime = DateTime.UtcNow.AddHours(7),
                });
            }
            else
            {
                var lightSignalHistory = await _lightsSignalsHistoryService.GetLastLightsSignalsHistory(deviceIp, lightSignal.Id);
                if(lightSignalHistory != null)
                {
                    lightSignalHistory.LastTime = DateTime.UtcNow.AddHours(7);
                    _lightsSignalsHistoryService.Update(lightSignalHistory);
                } 
            }

            if (await _userService.SaveAllChange())
            {
                var message = recordLightSignal.IsLight == true ? $"{line.Name} {cluster.Name} {lightSignal.ActionName} đã bật" : $"{line.Name} {cluster.Name} {lightSignal.ActionName} đã tắt";
                await _notificationHubService.SendNotification(message);
                await _notificationHubService.GetAllLight();
                _responseDto.Message = isLight == true ? "Bật thành công" : "Tắt thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = isLight == true ? "Lỗi trong quá trình bật" : "Lỗi trong quá trình tắt";
            return BadRequest(_responseDto);
        } 

        [HttpDelete("{deviceIp}/{lightSignalId}")]
        public async Task<IActionResult> Delete(string deviceIp, int lightSignalId)
        {
            var recordLightSignal = await _recordLightSignalService.Get(deviceIp, lightSignalId);
            if (recordLightSignal == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return BadRequest(_responseDto);
            }

            _recordLightSignalService.Delete(recordLightSignal);

            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Xóa thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình xóa";
            return BadRequest(_responseDto);
        }

        private async Task<Cluster> GetClusterByDeviceIp(string deviceIp)
        {
            var lightBox = await _lightBoxService.Get(deviceIp);
            Cluster cluster;
            if (lightBox.ClusterId != null)
            {
                cluster = await _clusterService.Get(lightBox.ClusterId ?? -1);
            }
            else
            {
                cluster = await _clusterService.GetByLightBox(deviceIp);
            }
            return cluster;
        }
    }
}
