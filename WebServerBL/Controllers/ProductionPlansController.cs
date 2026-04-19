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
    public class ProductionPlansController : ControllerBase
    {
        private readonly IProductionPlanService _productionPlanService;
        private readonly IProductService _productService;
        private readonly IOrderService _orderService;
        private readonly ITrackOutputService _trackOutputService;
        private readonly IUserService _userService;
        private readonly ILineService _lineService;
        private readonly IClusterService _clusterService;
        private readonly ITimeColumnService _timeColumnService;
        private readonly IButtonPressHistoryService _buttonPressHistoryService;
        protected ResponseDto _responseDto;
        private readonly IMapper _mapper;
        public ProductionPlansController(IProductionPlanService productionPlanService, IProductService productService, IUserService userService, IMapper mapper, ITrackOutputService trackOutputService, ILineService lineService, IClusterService clusterService, IOrderService orderService, ITimeColumnService timeColumnService, IButtonPressHistoryService buttonPressHistoryService)
        {
            _productionPlanService = productionPlanService;
            _productService = productService;
            _userService = userService;
            _responseDto = new ResponseDto();
            _mapper = mapper;
            _trackOutputService = trackOutputService;
            _lineService = lineService;
            _clusterService = clusterService;
            _orderService = orderService;
            _timeColumnService = timeColumnService;
            _buttonPressHistoryService = buttonPressHistoryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] ProductionPlanParams productionPlanParams)
        {
            var result = await _productionPlanService.GetAll(productionPlanParams);
            Response.AddPaginationHeader(new PaginationHeader(result.CurrentPage, result.PageSize, result.TotalCount, result.TotalPages));
           
            _responseDto.Result = result;
            return Ok(_responseDto);
        }

        [HttpGet("{trackOutputId}/{orderId}")]
        public async Task<IActionResult> Get(long trackOutputId, int orderId)
        {
            var result = await _productionPlanService.Get(trackOutputId, orderId);
            if (result == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }

            _responseDto.Result = result;
            return Ok(_responseDto);
        }
        [HttpGet("Efficiency/{trackOutputId}/{orderId}")]
        public async Task<IActionResult> Efficency(long trackOutputId, int orderId)
        {
            var productionPlan = await _productionPlanService.Get(trackOutputId, orderId);
            var trackOutput = await _trackOutputService.Get(trackOutputId);
            var cluster = await _clusterService.Get(trackOutput.ClusterId);
            var totalSeconds = await _timeColumnService.TotalSeconds(cluster.LineId, trackOutput.Date);
            var result = new EfficencyDto();

            if (productionPlan == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }

            double samOfEfficency = 3600/(totalSeconds / productionPlan.TargetOutput);
            result.Efficiency100 = 100;
            result.TargetOfEfficiency100 = productionPlan.TargetOutput;
            result.SamOfEfficiency100 = (int)Math.Ceiling(samOfEfficency);
            result.Efficiency = productionPlan.Efficiency;
            result.TargetOfEfficiency = productionPlan.TargetOfEfficiency;
            result.SamOfEfficiency = productionPlan.SamOfEfficiency;
            
            _responseDto.Result = result;
            return Ok(_responseDto);
        }

        [HttpPut("{trackOutputId}/{orderId}/{number}/{typeNumber}")]
        public async Task<IActionResult> Efficency(long trackOutputId, int orderId, double number, string typeNumber)
        {
            var productionPlan = await _productionPlanService.Get(trackOutputId, orderId);
            var trackOutput = await _trackOutputService.Get(trackOutputId);
            var cluster = await _clusterService.Get(trackOutput.ClusterId);
            var totalSeconds = await _timeColumnService.TotalSeconds(cluster.LineId, trackOutput.Date);
            var result = new EfficencyDto();

            if (productionPlan == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }

            double samOfEfficency = 3600 / (totalSeconds / productionPlan.TargetOutput);
            result.Efficiency100 = 100;
            result.TargetOfEfficiency100 = productionPlan.TargetOutput;
            result.SamOfEfficiency100 = (int)Math.Ceiling(samOfEfficency);
            
            if(typeNumber == "Efficiency")
            {
                result.Efficiency = (int)Math.Ceiling(number);
                result.TargetOfEfficiency = (int)Math.Ceiling((double)productionPlan.TargetOutput * (number / 100));
                result.SamOfEfficiency = (int)Math.Ceiling(samOfEfficency * (number / 100));
            }

            if (typeNumber == "TargetOfEfficiency")
            {
                var efficency = (int)Math.Ceiling((double)number/productionPlan.TargetOutput * 100);
                result.Efficiency = efficency;
                result.TargetOfEfficiency = (int)Math.Ceiling(number);
                result.SamOfEfficiency = (int)Math.Ceiling(samOfEfficency * (efficency / 100));
            }

            if (typeNumber == "SamOfEfficiency")
            {
                var efficency = (int)Math.Ceiling((double)number / samOfEfficency * 100);
                result.Efficiency = efficency;
                result.TargetOfEfficiency = (int)Math.Ceiling((double)productionPlan.TargetOutput * (efficency / 100));
                result.SamOfEfficiency = (int)Math.Ceiling(number);
            }

            productionPlan.Efficiency = result.Efficiency;
            productionPlan.TargetOfEfficiency = result.TargetOfEfficiency;
            productionPlan.SamOfEfficiency = result.SamOfEfficiency;
            _productionPlanService.Update(productionPlan);
            if(await _userService.SaveAllChange())
            {
                _responseDto.Result = result;
                _responseDto.Message = "Cập nhật thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Result = result;
            return BadRequest(_responseDto);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] ProductionPlanDto productionPlanDto)
        {
            var trackOutput = await _trackOutputService.Get(productionPlanDto.TrackOutputId);
            var order = await _orderService.Get(productionPlanDto.OrderId);
            if(trackOutput == null || order == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }

            _productionPlanService.Add(_mapper.Map<ProductionPlan>(productionPlanDto));
            if(await _userService.SaveAllChange())
            {
                _responseDto.Message = "Thêm thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình thêm";
            return BadRequest(_responseDto);
        }

        [HttpPost("add-for-line/{lineId}/{orderId}/{targetOutput}/{date}")]
        public async Task<IActionResult> AddForLine(int lineId, int orderId, int targetOutput, DateTime date)
        {
            var line = await _lineService.Get(lineId);
            var order = await _orderService.Get(orderId);
            if (line == null || order == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            var trackOutputs = await _trackOutputService.GetChartCluster(lineId, date);
            foreach ( var trackOutput in trackOutputs )
            {
                _productionPlanService.Add(new ProductionPlan
                {
                    TrackOutputId = trackOutput.Id,
                    OrderId = orderId,
                    TargetOutput = targetOutput,
                });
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

        [HttpPost("add-for-cluster/{clusterId}/{orderId}/{targetOutput}/{date}")]
        public async Task<IActionResult> AddForCluster(int clusterId, int orderId, int targetOutput, DateTime date)
        {
            var line = await _clusterService.Get(clusterId);
            var order = await _orderService.Get(orderId);
            if (line == null || order == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            var trackOutputs = await _trackOutputService.GetChartDetail(clusterId, date);
            foreach (var trackOutput in trackOutputs)
            {
                _productionPlanService.Add(new ProductionPlan
                {
                    TrackOutputId = trackOutput.Id,
                    OrderId = orderId,
                    TargetOutput = targetOutput,
                });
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
        public async Task<IActionResult> Update([FromBody] ProductionPlanDto productionPlanDto)
        {
            var result = await _productionPlanService.Get(productionPlanDto.TrackOutputId, productionPlanDto.OrderId);
            if (result == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            var trackOutput = await _trackOutputService.Get(productionPlanDto.TrackOutputId);
            if (trackOutput == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            productionPlanDto.EndNumber = productionPlanDto.StartNumber + productionPlanDto.TargetOutput;
            _mapper.Map(productionPlanDto, result);
            _productionPlanService.Update(result);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Thêm thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình thêm";
            return BadRequest(_responseDto);
        }

        [HttpPut("update-by-track-output")]
        public async Task<IActionResult> UpdateByTrackOutput([FromBody] ProductionPlanByTrackOutputDto productionPlanByTrackOutputDto)
        {
            var trackOutput = await _trackOutputService.Get(productionPlanByTrackOutputDto.TrackOutputId);
            if (trackOutput == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            var result = await _productionPlanService.GetAll(productionPlanByTrackOutputDto.TrackOutputId);
            if (result == null || result.Count == 0)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Chưa có đơn hàng nào được thêm vào";
                return NotFound(_responseDto);
            }

            foreach (var item in result)
            {
                item.StartOutput = productionPlanByTrackOutputDto.StartOutput;
                item.OutputTheDayBefore = productionPlanByTrackOutputDto.OutputTheDayBefore;
                item.TargetOutput = productionPlanByTrackOutputDto.TargetOutput;

                _productionPlanService.Update(item);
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

        [HttpPut("update-manual/{date}")]
        public async Task<IActionResult> UpdateManual(DateTime date)
        {
            var theDayBefore = await _trackOutputService.GetDayBefore(date);
            var trackOutputs = await _trackOutputService.GetAll(date);
            var trackOutputIds = trackOutputs.Select(x => x.Id).ToList();
            var productionPlans = await _productionPlanService.GetByTrackOutputIds(trackOutputIds);
            
            foreach (var productionPlan in productionPlans)
            {
                var trackOutputTheDayBefore = await _trackOutputService.GetTheDayBefore(productionPlan.TrackOutputId, theDayBefore);
                if (trackOutputTheDayBefore != null)
                {
                    var produtionPlansTheDayBefore = await _productionPlanService.GetAll(trackOutputTheDayBefore.Id);
                    var produtionPlanTheDayBefore = produtionPlansTheDayBefore.FirstOrDefault(x=>x.OrderId == productionPlan.OrderId);
                    if (produtionPlanTheDayBefore != null)
                    {
                        var startOutput = produtionPlanTheDayBefore.StartOutput + produtionPlanTheDayBefore.Output + trackOutputTheDayBefore.SupplementOutput;
                        productionPlan.IsManual = false;
                        productionPlan.StartOutput = startOutput;
                        productionPlan.EndNumber = startOutput + productionPlan.TargetOutput;
                    }
                    else
                    {
                        var startOutput = productionPlan.StartNumber - 1;
                        productionPlan.IsManual = true;
                        productionPlan.StartOutput = productionPlan.StartNumber != 0 ? startOutput : 0;
                        productionPlan.EndNumber = startOutput + productionPlan.TargetOutput;
                    }
                }
                _productionPlanService.Update(productionPlan);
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

        //[Authorize(Roles = "ADMIN")]
        [HttpPut("update-start-number/{date}")]
        public async Task<IActionResult> UpdateTheDayBeforeColumn(DateTime date)
        {
            var trackOutputs = await _trackOutputService.GetAll(date);
            var theDayBefore = await _trackOutputService.GetDayBefore(date);
            var theDateOnlyBefore = DateOnly.FromDateTime(theDayBefore);

            foreach (var trackOutput in trackOutputs)
            {
                var cluster = await _clusterService.Get(trackOutput.ClusterId);
                var timeColumns = await _timeColumnService.GetAll(cluster.LineId, DateOnly.FromDateTime(date));
                var productionPlans = await _productionPlanService.GetByTrackOutputId(trackOutput.Id);
                if(productionPlans.Count == 0) continue;
                var trackOutputTheDayBefore = await _trackOutputService.Get(trackOutput.ClusterId, trackOutput.DetailId, theDayBefore);
                var lastProductionPlan = productionPlans.LastOrDefault();

                List<Task> columnTask = new List<Task>();
                List<int> timeColumnOutputs = new List<int>();
                foreach (var column in timeColumns)
                {
                    columnTask.Add(Task.Run(async () =>
                    {
                        var output = await _buttonPressHistoryService.SumOutputByTime(trackOutput.Id, column.StartTime, column.EndTime, DateOnly.FromDateTime(trackOutput.Date));
                        timeColumnOutputs.Add(output);
                    }));
                }
                await Task.WhenAll(columnTask);
                int totalOutput = timeColumnOutputs.Sum(x => x) + trackOutput.SupplementOutput;

                foreach (var productionPlan in productionPlans)
                {
                    bool isLast = (lastProductionPlan == productionPlan);
                    var productionPlanTheDayBefore = trackOutputTheDayBefore == null ? new ProductionPlan() : await _productionPlanService.Get(trackOutputTheDayBefore.Id, productionPlan.OrderId);
                    var startOutput = productionPlanTheDayBefore == null ? 0 : productionPlanTheDayBefore.StartOutput + productionPlanTheDayBefore.Output;
                    
                    productionPlan.OutputTheDayBefore = productionPlanTheDayBefore == null ? 0 : productionPlanTheDayBefore.Output;
                    var supplementOutput = trackOutputTheDayBefore == null ? 0 : trackOutputTheDayBefore.SupplementOutput;
                    
                    productionPlan.StartOutput = productionPlan.StartNumber == 0 ? 0 : productionPlan.StartNumber - 1;

                    productionPlan.EndNumber = productionPlan.StartNumber + productionPlan.TargetOutput - 1;
                    if (!isLast)
                    {
                        if (totalOutput >= productionPlan.TargetOutput)
                        {
                            productionPlan.Output = productionPlan.TargetOutput;
                        }
                        else
                        {
                            productionPlan.Output = totalOutput;
                        }
                    }
                    else
                    {
                        productionPlan.Output = totalOutput > 0 ? totalOutput : 0;
                    }
                    
                    totalOutput = totalOutput - productionPlan.TargetOutput;
                    _productionPlanService.Update(productionPlan);
                }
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

        [HttpDelete("{trackOutputId}/{orderId}")]
        public async Task<IActionResult> Delete(long trackOutputId, int orderId)
        {
            var result = await _productionPlanService.Get(trackOutputId, orderId);
            if (result == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            _productionPlanService.Delete(result);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Xóa thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình xóa";
            return BadRequest(_responseDto);
        }

        [HttpGet("order-by-line/{lineId}/{date}")]
        public async Task<IActionResult> OrderByLine(int lineId, DateTime date)
        {
            var line = await _lineService.Get(lineId);
            if (line == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            var clusters = await _clusterService.GetClusters(lineId);
            var clusterIds = clusters.Select(c => c.Id).ToList();
            var trackOutputs = await _trackOutputService.GetByClusterIdsForDate(clusterIds, date.Date);
            var trackOutputIds = trackOutputs.Select(c => c.Id).ToList();
            var productionPlans = await _productionPlanService.GetByTrackOutputIds(trackOutputIds);
            var orderIds = productionPlans.Select(x=>x.OrderId).Distinct().ToList();
            var order = await _orderService.GetByIds(orderIds);
            _responseDto.Result = order;
            return Ok(_responseDto);
        }

        [HttpDelete("remove-all-by-line/{lineId}/{orderId}/{date}")]
        public async Task<IActionResult> RemoveAllByLine(int lineId, int orderId, DateTime date)
        {
            var clusters = await _clusterService.GetClusters(lineId);
            var clusterIds = clusters.Select(c => c.Id).ToList();
            var trackOutputs = await _trackOutputService.GetByClusterIdsForDate(clusterIds, date.Date);
            var trackOutputIds = trackOutputs.Select(c => c.Id).ToList();
            var productionPlans = await _productionPlanService.GetByTrackOutputIds(trackOutputIds);
            productionPlans = productionPlans.Where(x => x.OrderId == orderId).ToList();
            _productionPlanService.DeleteRange(productionPlans);

            if(await _userService.SaveAllChange())
            {
                _responseDto.Message = "Xóa thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình xóa";
            return BadRequest(_responseDto);
        }

        [HttpDelete("remove-all-by-cluster/{clusterId}/{orderId}/{date}")]
        public async Task<IActionResult> RemoveAllByCluster(int clusterId, int orderId, DateTime date)
        {
            var trackOutputs = await _trackOutputService.GetByClusterIdForDate(clusterId, date.Date);
            var trackOutputIds = trackOutputs.Select(c => c.Id).ToList();
            var productionPlans = await _productionPlanService.GetByTrackOutputIds(trackOutputIds);
            productionPlans = productionPlans.Where(x => x.OrderId == orderId).ToList();
            _productionPlanService.DeleteRange(productionPlans);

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
