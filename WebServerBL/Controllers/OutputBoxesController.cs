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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebServerBL.Controllers
{
    [EnableRateLimiting("api")]
    [Route("api/[controller]")]
    [ApiController]
    public class OutputBoxesController : ControllerBase
    {
        private readonly IOutputBoxService _outputBoxService;
        private readonly ITrackOutputService _trackOutputService;
        private readonly IButtonPressHistoryService _buttonPressHistoryService;
        private readonly IClusterDiagramDetailService _clusterDiagramDetailService;
        private readonly IUserService _userService;
        private readonly ITimeColumnService _timeColumnService;
        private readonly IProductionPlanService _productionPlanService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;

        public OutputBoxesController(IOutputBoxService outputBoxService, IMapper mapper, IUserService userService, ITrackOutputService trackOutputService, IButtonPressHistoryService buttonPressHistoryService, IClusterDiagramDetailService clusterDiagramDetailService, ITimeColumnService timeColumnService, IProductionPlanService productionPlanService)
        {
            _outputBoxService = outputBoxService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _userService = userService;
            _trackOutputService = trackOutputService;
            _buttonPressHistoryService = buttonPressHistoryService;
            _clusterDiagramDetailService = clusterDiagramDetailService;
            _timeColumnService = timeColumnService;
            _productionPlanService = productionPlanService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] OutputBoxParams outputBoxParams)
        {
            var result = await _outputBoxService.GetAll(outputBoxParams);
            Response.AddPaginationHeader(new PaginationHeader(result.CurrentPage, result.PageSize, result.TotalCount, result.TotalPages));
            _responseDto.Result = result;
            return Ok(_responseDto);
        }

        [HttpGet("available-box/{lineId}")]
        public async Task<IActionResult> AvailableBox([FromQuery] GlobalParams globalParams, int lineId)
        {
            var result = await _outputBoxService.GetAll(lineId);
            _responseDto.Result = result;
            if (globalParams.Language == "en")
            {
                foreach (var item in result)
                {
                    item.Name = item.EnglishName != null ? item.EnglishName : item.Name;
                }
            }
            return Ok(_responseDto);
        }

        [HttpGet("{deviceCode}")]
        public async Task<IActionResult> Get(string deviceCode)
        {
            var result = await _outputBoxService.Get(deviceCode);
            if (result == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }

            _responseDto.Result = result;
            return Ok(_responseDto);
        }
        [HttpGet("output-device/{ip}")]
        public async Task<IActionResult> OutputDevice(string ip)
        {
            var box = await _outputBoxService.Get(ip);
            var trackOutput = await _trackOutputService.Get(ip);

            if (box == null || trackOutput == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Result = box == null ? 6666 : 7777;
                _responseDto.Message = box == null ? "Không tìm thấy thiết bị" : "Chi tiết chưa được ban hành";
                return NotFound(_responseDto);
            }
            var timeColumns = await _timeColumnService.GetAll(trackOutput.Cluster.LineId, DateOnly.FromDateTime(DateTime.Now));

            List<int> timeColumnOutputs = new List<int>();
            foreach (var column in timeColumns)
            {
                var actualOutputByTime = await _buttonPressHistoryService.SumOutputByTime(trackOutput.Id, column.StartTime, column.EndTime, DateOnly.FromDateTime(trackOutput.Date.Date));
                timeColumnOutputs.Add(actualOutputByTime);
            }
            int output = timeColumnOutputs.Sum(x => x);
            _responseDto.Result = output;
            return Ok(_responseDto);
        }

        [HttpGet("output-and-second/{ip}")]
        public async Task<IActionResult> OutputAndSecond(string ip)
        {
            var box = await _outputBoxService.Get(ip);
            var trackOutput = await _trackOutputService.Get(ip);

            if (box == null || trackOutput == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Result = box == null ? 6666 : 7777;
                _responseDto.Message = box == null ? "Không tìm thấy thiết bị" : "Chi tiết chưa được ban hành";
                return NotFound(_responseDto);
            }

            var productionPlans = await _productionPlanService.GetAll(trackOutput.Id);
            int normOutput = 0;

            foreach (var productionPlan in productionPlans)
            {
                normOutput += productionPlan.TargetOutput;
            }

            normOutput = productionPlans.Count > 0 ? normOutput : trackOutput.NormOutput;
            var timeColumns = await _timeColumnService.GetAll(trackOutput.Cluster.LineId, DateOnly.FromDateTime(DateTime.Now));
            List<int> timeColumnOutputs = new List<int>();
            //var tasks = new List<Task>();
            foreach (var column in timeColumns)
            {
                //tasks.Add(Task.Run(async () =>
                //{
                var actualOutputByTime = await _buttonPressHistoryService.SumOutputByTime(trackOutput.Id, column.StartTime, column.EndTime, DateOnly.FromDateTime(trackOutput.Date.Date));
                timeColumnOutputs.Add(actualOutputByTime);
                //}));
            }
            var currentDateOnly = DateOnly.FromDateTime(DateTime.Now.Date);

            int totalSecondsUntilNow = await _timeColumnService.TotalSecondsUntilNow(trackOutput.Cluster.LineId, currentDateOnly);
            //await Task.WhenAll(tasks);
            double targetByRealTime = await _timeColumnService.TargetActualBySeconds(trackOutput.Cluster.LineId, normOutput, DateOnly.FromDateTime(trackOutput.Date));
            double totalSeconds = await _timeColumnService.TotalSeconds(trackOutput.Cluster.LineId, trackOutput.Date);
            int output = timeColumnOutputs.Sum(x => x);
            //int sam = normOutput == 0 ? 0 : (int)Math.Ceiling(3600 / (totalSeconds / normOutput));
            int sam = output == 0 ? 0 : (int)Math.Ceiling((double) (totalSecondsUntilNow / output));
            _responseDto.Result = new
            {
                output,
                sam,
                tagetByRealTime = (int)Math.Ceiling(targetByRealTime)
            };
            return Ok(_responseDto);
        }

        [HttpPost("increases/{ip}")]
        public async Task<IActionResult> Increases(string ip)
        {
            var box = await _outputBoxService.Get(ip);
            var clusterDiagramDetail = await _clusterDiagramDetailService.Get(ip);
            var trackOutput = await _trackOutputService.Get(ip);
            if (box == null || trackOutput == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Result = box == null ? 6666 : 7777;
                _responseDto.Message = box == null ? "Không tìm thấy thiết bị" : "Chi tiết chưa được ban hành";
                return NotFound(_responseDto);
            }
            var timeColumns = await _timeColumnService.GetAll(trackOutput.Cluster.LineId, DateOnly.FromDateTime(DateTime.Now));

            List<int> timeColumnOutputs = new List<int>();
            foreach (var column in timeColumns)
            {
                var actualOutputByTime = await _buttonPressHistoryService.SumOutputByTime(trackOutput.Id, column.StartTime, column.EndTime, DateOnly.FromDateTime(trackOutput.Date.Date));
                timeColumnOutputs.Add(actualOutputByTime);
            }

            int output = timeColumnOutputs.Sum(x => x) + box.ButtonValueIncreases;
            _buttonPressHistoryService.Add(new ButtonPressHistory
            {
                TrackOutputId = trackOutput.Id,
                Quantity = box.ButtonValueIncreases,
                Output = output,
                CreateTime = await _timeColumnService.SetDateTimeNow()
            });

            _trackOutputService.Update(trackOutput);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Result = output;
                _responseDto.Message = "Ghi nhận tăng thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình ghi nhận tăng";
            return BadRequest();
        }

        [HttpPost("decreases/{ip}")]
        public async Task<IActionResult> Decreases(string ip)
        {
            var box = await _outputBoxService.Get(ip);
            var clusterDiagramDetail = await _clusterDiagramDetailService.Get(ip);
            var trackOutput = await _trackOutputService.Get(ip);
            if (box == null || trackOutput == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Result = box == null ? 6666 : 7777;
                _responseDto.Message = box == null ? "Không tìm thấy thiết bị" : "Chi tiết chưa được ban hành";
                return NotFound(_responseDto);
            }
            var timeColumns = await _timeColumnService.GetAll(trackOutput.Cluster.LineId, DateOnly.FromDateTime(DateTime.Now));

            List<int> timeColumnOutputs = new List<int>();
            foreach (var column in timeColumns)
            {
                var actualOutputByTime = await _buttonPressHistoryService.SumOutputByTime(trackOutput.Id, column.StartTime, column.EndTime, DateOnly.FromDateTime(trackOutput.Date.Date));
                timeColumnOutputs.Add(actualOutputByTime);
            }
            var sum = timeColumnOutputs.Sum(x => x);
            if (sum == 0)
            {
                _responseDto.Result = 0;
                _responseDto.Message = "Không thể giảm được nữa";
                return Ok(_responseDto);
            }
            int output = sum + box.ButtonValueDecreases;
            _buttonPressHistoryService.Add(new ButtonPressHistory
            {
                TrackOutputId = trackOutput.Id,
                Quantity = box.ButtonValueDecreases,
                Output = output,
                CreateTime = await _timeColumnService.SetDateTimeNow()
            });

            _trackOutputService.Update(trackOutput);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Result = output;
                _responseDto.Message = "Ghi nhận giảm thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình ghi nhận giảm";
            return BadRequest();
        }

        [HttpPost("insert-value/{ip}/{value}")]
        public async Task<IActionResult> InsertValue(string ip, int value)
        {
            var box = await _outputBoxService.Get(ip);
            var clusterDiagramDetail = await _clusterDiagramDetailService.Get(ip);
            var trackOutput = await _trackOutputService.Get(ip);
            var createTime = DateTime.Now;
            if (box == null || trackOutput == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Result = box == null ? 6666 : 7777;
                _responseDto.Message = box == null ? "Không tìm thấy thiết bị" : "Chi tiết chưa được ban hành";
                return NotFound(_responseDto);
            }
            var timeColumns = await _timeColumnService.GetAll(trackOutput.Cluster.LineId, DateOnly.FromDateTime(DateTime.Now));
            var s = 0;
            List<int> timeColumnOutputs = new List<int>();
            foreach (var column in timeColumns)
            {
                var actualOutputByTime = await _buttonPressHistoryService.SumOutputByTime(trackOutput.Id, column.StartTime, column.EndTime, DateOnly.FromDateTime(trackOutput.Date.Date));
                timeColumnOutputs.Add(actualOutputByTime);
                s += actualOutputByTime;
                if (_timeColumnService.IsDateTimeInRange(DateOnly.FromDateTime(createTime), column.StartTime, column.EndTime)
                    && actualOutputByTime + value < 0)
                {
                    _responseDto.Result = s;
                    _responseDto.Message = "Không thể giảm được nữa";
                    return Ok(_responseDto);
                }
            }
            var sum = timeColumnOutputs.Sum(x => x);
            if (sum == 0 && value < 0)
            {
                _responseDto.Result = 0;
                _responseDto.Message = "Không thể giảm được nữa";
                return Ok(_responseDto);
            }
            int output = timeColumnOutputs.Sum(x => x) + value;
            _buttonPressHistoryService.Add(new ButtonPressHistory
            {
                TrackOutputId = trackOutput.Id,
                Quantity = value,
                Output = output,
                CreateTime = await _timeColumnService.SetDateTimeNow()
            });

            _trackOutputService.Update(trackOutput);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Result = output;
                _responseDto.Message = value > 0 ? "Ghi nhận tăng thành công" : "Ghi nhận giảm thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình ghi nhận";
            return BadRequest();
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] OutputBoxDto outputBoxDto)
        {
            if (await _outputBoxService.IsExists(outputBoxDto.DeviceCode))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Ip đã tồn tại";
                return BadRequest(_responseDto);
            }

            _outputBoxService.Add(_mapper.Map<OutputBox>(outputBoxDto));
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
        public async Task<IActionResult> Update([FromBody] OutputBoxDto outputBoxDto)
        {
            var outputBox = await _outputBoxService.Get(outputBoxDto.DeviceCode);
            if (outputBox == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            _mapper.Map(outputBoxDto, outputBox);
            _outputBoxService.Update(outputBox);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Cập nhật thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình cập nhật";
            return BadRequest(_responseDto);
        }

        [HttpDelete("{deviceCode}")]
        public async Task<IActionResult> Delete(string deviceCode)
        {
            var result = await _outputBoxService.Get(deviceCode);
            if (result == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            _outputBoxService.Delete(result);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Xóa thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình xóa";
            return BadRequest(_responseDto);
        }

        [HttpPost("create/{num}/{start}/{end}")]
        public async Task<IActionResult> CreateOutputBoxes(int num, int start, int end)
        {
            for (int i = start; i <= end; i++)
            {
                var deviceCode = $"192.168.{num}.{i}";
                if (!await _outputBoxService.IsExists(deviceCode))
                {
                    _outputBoxService.Add(new OutputBox
                    {
                        DeviceCode = deviceCode,
                        ButtonValueDecreases = -1,
                        ButtonValueIncreases = 1,
                        Name = $"Hộp {num}.{i}",
                        EnglishName = $"Box {num}.{i}"
                    });
                }
            }
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Tạo thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình tạo";
            return BadRequest(_responseDto);
        }

    }
}
