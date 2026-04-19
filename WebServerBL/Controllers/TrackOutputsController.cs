using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Concurrent;
using System.Data.SqlTypes;
using System.Diagnostics.Metrics;
using System.Dynamic;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Extensions;
using WebServerBL.Helpers;
using WebServerBL.Services.IServices;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebServerBL.Controllers
{
    [EnableRateLimiting("api")]
    [Route("api/[controller]")]
    [ApiController]
    public class TrackOutputsController : ControllerBase
    {
        private readonly ITrackOutputService _trackOutputService;
        private readonly IClusterDiagramDetailService _clusterDiagramDetailService;
        private readonly IClusterDiagramService _clusterDiagramService;
        private readonly IClusterService _clusterService;
        private readonly ICacheService _cacheService;
        private readonly ILineService _lineService;
        private readonly IDetailService _detailService;
        private readonly IUserService _userService;
        private readonly IUserLineService _userLineService;
        private readonly ITimeColumnService _timeColumnService;
        private readonly IButtonPressHistoryService _buttonPressHistoryService;
        private readonly IColorOfProportionService _colorOfProportionService;
        private readonly IOutputBoxService _outputBoxService;
        private readonly IProductionPlanService _productionPlanService;
        private readonly IMapper _mapper;
        private readonly IWorkerService _workerService;
        private readonly IEnterpriseService _enterpriseService;
        protected ResponseDto _responseDto;

        public TrackOutputsController(ITrackOutputService trackOutputService, IMapper mapper, IUserService userService, IClusterDiagramDetailService clusterDiagramDetailService, IClusterDiagramService clusterDiagramService, IClusterService clusterService, IDetailService detailService, ITimeColumnService timeColumnService, IButtonPressHistoryService buttonPressHistoryService, ILineService lineService, IColorOfProportionService colorOfProportionService, IOutputBoxService outputBoxService, IProductionPlanService productionPlanService, IUserLineService userLineService, IWorkerService workerService, ICacheService cacheService, IEnterpriseService enterpriseService)
        {
            _trackOutputService = trackOutputService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _userService = userService;
            _clusterDiagramDetailService = clusterDiagramDetailService;
            _clusterDiagramService = clusterDiagramService;
            _clusterService = clusterService;
            _detailService = detailService;
            _timeColumnService = timeColumnService;
            _buttonPressHistoryService = buttonPressHistoryService;
            _lineService = lineService;
            _colorOfProportionService = colorOfProportionService;
            _outputBoxService = outputBoxService;
            _productionPlanService = productionPlanService;
            _userLineService = userLineService;
            _workerService = workerService;
            _cacheService = cacheService;
            _enterpriseService = enterpriseService;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] TrackOutputParams trackOutputParams)
        {
            var lineIds = await _userLineService.GetLineIdsByUser(User.GetUserId());
            trackOutputParams.FilterByLineIds = lineIds;
            var resultTask = _trackOutputService.GetAll(trackOutputParams);
            var timeColumnsTask = _timeColumnService.GetAll(DateOnly.FromDateTime(trackOutputParams.Date ?? DateTime.Now));
            await Task.WhenAll(resultTask, timeColumnsTask);
            var result = await resultTask;
            var timeColumns = await timeColumnsTask;

            var trackOutputs = new List<ExpandoObject>();
            var tasks = new List<Task>();

            foreach (var item in result)
            {
                tasks.Add(Task.Run(async () =>
                {
                    var box = await _outputBoxService.Get(item.DeviceIp);
                    var line = await _lineService.Get(item.Cluster.LineId);
                    var timeColumn = timeColumns.Where(x => x.LineId == line.Id).ToList();
                    var productionPlans = await _productionPlanService.GetAll(item.Id);
                    var user = await _userService.GetUserByIdAsync(item.UserId!);
                    var worker = await _workerService.GetAsync(item.WorkerId ?? 0);
                    var lastCluster = await _trackOutputService.GetLastCluster(line.Id, item.Date);
                    var lastDetail = await _trackOutputService.GetLastDetail(lastCluster, item.Date);
                    bool isLast = lastDetail.Id == item.Id;
                    dynamic trackOutput = new ExpandoObject();
                    trackOutput.Id = item.Id;
                    trackOutput.UserId = user != null ? user.Id : null;
                    trackOutput.FullName = user != null ? user.FullName : null;
                    trackOutput.UserCode = user != null ? user.UserCode : null;
                    trackOutput.WorkerId = worker != null ? worker.Id : (int?)null;
                    trackOutput.WorkerName = worker != null ? worker.FullName : null;
                    trackOutput.WorkerCode = worker != null ? worker.Code : null;
                    trackOutput.CountDown = item.CountDown;
                    trackOutput.SerialNumber = item.SerialNumber;
                    trackOutput.ClusterId = item.ClusterId;
                    trackOutput.ClusterDiagramId = item.ClusterDiagramId;
                    trackOutput.DetailId = item.DetailId;
                    trackOutput.StartNumber = item.StartNumber;
                    trackOutput.EndNumber = item.EndNumber;
                    trackOutput.Output = item.Output;
                    trackOutput.StartOutput = item.StartOutput;
                    trackOutput.Date = item.Date;
                    trackOutput.LineId = line.Id;
                    trackOutput.LineCode = line.SerialNumber;
                    trackOutput.LineName = trackOutputParams.Language == "en" && line.EnglishName != null ? line.EnglishName : line.Name;
                    trackOutput.Cluster = item.Cluster;
                    trackOutput.ClusterName = trackOutputParams.Language == "en" && item.Cluster.EnglishName != null ? item.Cluster.EnglishName : item.Cluster.Name;
                    trackOutput.ClusterSerialNumber = item.Cluster.SerialNumber;
                    trackOutput.Detail = item.Detail;
                    trackOutput.DetailName = trackOutputParams.Language == "en" && item.Detail.EnglishName != null ? item.Detail.EnglishName : item.Detail.Name;
                    trackOutput.DeviceIp = item.DeviceIp;
                    trackOutput.DeviceName = box == null ? "" : trackOutputParams.Language == "en" && box.EnglishName != null ? box.EnglishName : box.Name;
                    trackOutput.IsOrder = productionPlans.Count > 0 ? true : false;
                    trackOutput.Height = productionPlans.Count > 0 ? 2 : 1;
                    trackOutput.IsLast = isLast;
                    trackOutput.SupplementOutput = item.SupplementOutput;
                    trackOutput.EmployeeQuantity = item.EmployeeQuantity;
                    var outputTheDayBefore = "";
                    var registrationNumber = "";
                    int normOutput = 0;
                    foreach (var productionPlan in productionPlans)
                    {
                        outputTheDayBefore += $"{productionPlan.Order.Code}: \n     {productionPlan.OutputTheDayBefore} / {productionPlan.StartOutput} \n";
                        registrationNumber += $"{productionPlan.Order.Code}: \n     {productionPlan.StartNumber} -> {productionPlan.EndNumber} = {productionPlan.TargetOutput} \n";
                        normOutput += productionPlan.TargetOutput;
                    }
                    normOutput = productionPlans.Count > 0 ? normOutput : item.NormOutput;
                    trackOutput.NormOutput = normOutput;
                    trackOutput.OutputTheDayBefore = outputTheDayBefore.Length == 0 ? $"{item.Output} / {item.StartOutput}" :
                    outputTheDayBefore.Substring(0, outputTheDayBefore.Length - 2);
                    trackOutput.RegistrationNumber = registrationNumber.Length == 0 ? $"{item.StartNumber} -> {item.EndNumber} = {normOutput}" :
                    registrationNumber.Substring(0, registrationNumber.Length - 2);
                    List<int> timeColumnOutputs = new List<int>();

                    var currentDateOnly = DateOnly.FromDateTime(item.Date.Date);
                    var currentTimeOnly = TimeOnly.FromDateTime(DateTime.Now);
                    var columnTasks = new List<Task>();

                    foreach (var column in timeColumn)
                    {
                        columnTasks.Add(Task.Run(async () =>
                        {
                            var output = await _buttonPressHistoryService.SumOutputByTime(item.Id, column.StartTime, column.EndTime, currentDateOnly);

                            if (_timeColumnService.IsDateTimeInRange(currentDateOnly, column.StartTime, column.EndTime))
                            {
                                column.EndTime = currentTimeOnly;
                            }

                            var targetBySeconds = await _timeColumnService.TargetBySeconds(line.Id, normOutput, column.TimeOff, column.StartTime, column.EndTime, currentDateOnly, column);

                            double rate = targetBySeconds == 0 ? 0 : (output / targetBySeconds) * 100;
                            rate = double.IsNaN(rate) || double.IsInfinity(rate) ? 0 : rate;

                            var color = await _colorOfProportionService.GetColorByRate(rate);
                            var isPing = await _colorOfProportionService.CheckPing(rate);
                            ((IDictionary<string, object>)trackOutput).Add(column.NameColumn, new { output, color = $"#{color}", isPing });
                            timeColumnOutputs.Add(output);
                        }));
                    }

                    await Task.WhenAll(columnTasks);

                    var actualOutput = timeColumnOutputs.Sum(x => x);
                    trackOutput.ActualOutput = actualOutput;
                    trackOutput.ActualOutputColor = "#" + await _colorOfProportionService.GetColorByRate(normOutput == 0 ? 0 : (actualOutput / normOutput) * 100);
                    trackOutputs.Add(trackOutput);
                }));
            }

            await Task.WhenAll(tasks);
            var orderedTrackOutputs = trackOutputs
                .OrderBy(x => ((IDictionary<string, object>)x)["LineCode"])
                .ThenBy(x => ((IDictionary<string, object>)x)["ClusterSerialNumber"])
                .ThenBy(x => ((IDictionary<string, object>)x)["SerialNumber"])
                .ToList();
            Response.AddPaginationHeader(new PaginationHeader(result.CurrentPage, result.PageSize, result.TotalCount, result.TotalPages));

            _responseDto.Result = orderedTrackOutputs;
            return Ok(_responseDto);
        }

        [Authorize]
        [HttpGet("dashboard2/{startDate}/{endDate}")]
        public async Task<IActionResult> Dashboard2All(DateTime startDate, DateTime endDate)
        {
            var dashboard2s = new List<Dashboard2Dto>();
            var dates = GetDatesInRange(startDate, endDate);

            foreach (var date in dates)
            {
                var dashboard2sbyDate = await Dashboard2AllByDate(date);
                dashboard2s.AddRange(dashboard2sbyDate);
            }

            _responseDto.Result = dashboard2s;
            return Ok(_responseDto);
        }

        [HttpGet("dashboard2/{startDate}/{endDate}/{lineId}")]
        public async Task<IActionResult> Dashboard2(DateTime startDate, DateTime endDate, int lineId)
        {
            var dashboard2s = new List<Dashboard2Dto>();
            var dates = GetDatesInRange(startDate, endDate);

            foreach (var date in dates)
            {
                var dashboard2sbyDate = await Dashboard2ByDate(date, lineId);
                dashboard2s.AddRange(dashboard2sbyDate);
            }

            _responseDto.Result = dashboard2s;
            return Ok(_responseDto);
        }

        [Authorize]
        [HttpGet("output-chart/{date}")]
        public async Task<IActionResult> OutputChart([FromQuery] GlobalParams globalParams, DateTime date)
        {
            var result = await _trackOutputService.GetChartLine(date);
            var lineIds = await _userLineService.GetLineIdsByUser(User.GetUserId());
            var timeColumns = await _timeColumnService.GetAll(DateOnly.FromDateTime(date));
            var trackOutputs = new List<ExpandoObject>();
            var colorOfProportions = await _colorOfProportionService.GetAll();
            var legends = colorOfProportions.Select(c => new
            {
                seriesColor = $"#{c.ColorCode}",
                seriesBgColor = $"#{c.ColorCode}78",
                seriesTitle = $"{c.StartingRate} - {c.EndingRate}%"
            }).ToList();
            legends.Add(new
            {
                seriesColor = $"#0ea5e9",
                seriesBgColor = $"#0ea5e978",
                seriesTitle = "Mục tiêu"
            });
            List<string> lineNames = new List<string>();
            List<Task> tasks = new List<Task>();
            foreach (var lineId in lineIds)
            {
                tasks.Add(Task.Run(async () =>
                {
                    var line = await _lineService.Get(lineId);
                    var lastClusterId = await _trackOutputService.GetLastCluster(lineId, date);
                    var lastDetail = await _trackOutputService.GetLastDetail(lastClusterId, date);
                    var timeColumnsByLine = timeColumns.Where(x => x.LineId == lineId).ToList();
                    var lineName = line.Name;
                    if (globalParams.Language == "en" && line.EnglishName != null)
                    {
                        lineName = line.EnglishName;
                    }
                    dynamic trackOutput = new ExpandoObject();
                    trackOutput.Label = lineName;

                    trackOutput.LineCode = line.SerialNumber;
                    trackOutput.TargetOutput = lastDetail.NormOutput;
                    var currentDateOnly = DateOnly.FromDateTime(lastDetail.Date.Date);
                    var currentTimeOnly = TimeOnly.FromDateTime(DateTime.Now);
                    double actualOutput = timeColumnsByLine.Sum(column =>
                    _buttonPressHistoryService.SumOutputByTime(lastDetail.Id, column.StartTime, column.EndTime, DateOnly.FromDateTime(lastDetail.Date.Date)).Result);
                    double rate = lastDetail.NormOutput != 0 ? actualOutput / lastDetail.NormOutput * 100 : 0;
                    var color = await _colorOfProportionService.GetColorByRate(rate);
                    double targetByRealTime = date.Date < DateTime.Now.Date ? lastDetail.NormOutput : await _timeColumnService.TargetActualBySeconds(line.Id, lastDetail.NormOutput, currentDateOnly);
                    double rateByRealTime = lastDetail.NormOutput != 0 ? actualOutput / targetByRealTime * 100 : 0;
                    trackOutput.ActualOutput = actualOutput;
                    trackOutput.AchievedRate = lastDetail.NormOutput != 0 ? $"{actualOutput}/{lastDetail.NormOutput}({rate:F2}%)" : "";
                    trackOutput.TargetBorderColor = "#0ea5e9";
                    trackOutput.TargetBackgroundColor = "#0ea5e978";
                    trackOutput.BorderColor = $"#{color}";
                    trackOutput.BackgroundColor = $"#{color}78";
                    trackOutput.TargetByRealTime = targetByRealTime;
                    trackOutput.AchievedRateByRealTime = lastDetail.NormOutput != 0 ? $"{actualOutput}/{targetByRealTime}({(int)Math.Ceiling(rateByRealTime)}%)" : "";
                    trackOutput.RateByRealTime = rateByRealTime;
                    trackOutput.RateByRealTimeColor = "#" + await _colorOfProportionService.GetColorByRate(rateByRealTime);
                    trackOutputs.Add(trackOutput);
                    lineNames.Add(lineName);
                }));
            }
            var nameChart = $"Biểu đồ năng suất chuyền - {date.Date.ToShortDateString()}";
            if (globalParams.Language == "en")
            {
                nameChart = $"Line productivity chart - {date.Date.ToShortDateString()}";
            }
            await Task.WhenAll(tasks);
            var orderedTrackOutputs = trackOutputs
                .OrderBy(x => ((IDictionary<string, object>)x)["LineCode"])
                .ToList();
            _responseDto.Result = new
            {
                legends,
                nameChart,
                contentChart = "",
                lines = lineNames.OrderBy(x => x),
                trackOutputs = orderedTrackOutputs
            };
            return Ok(_responseDto);
        }

        [HttpGet("output-detail-in-line-chart/{lineId}/{date}")]
        public async Task<IActionResult> OutputDetailInLineChart([FromQuery] GlobalParams globalParams, int lineId, DateTime date)
        {
            var result = await _trackOutputService.GetChartCluster(lineId, date);
            var timeColumns = await _timeColumnService.GetAll(lineId, DateOnly.FromDateTime(date));
            var trackOutputs = new List<ExpandoObject>();
            var colorOfProportions = await _colorOfProportionService.GetAll();
            var legends = colorOfProportions.Select(c => new
            {
                seriesColor = $"#{c.ColorCode}",
                seriesBgColor = $"#{c.ColorCode}78",
                seriesTitle = $"{c.StartingRate} - {c.EndingRate}%"
            }).ToList();
            legends.Add(new
            {
                seriesColor = $"#0ea5e9",
                seriesBgColor = $"#0ea5e978",
                seriesTitle = "Mục tiêu"
            });
            var tasks = new List<Task>();
            foreach (var item in result)
            {
                tasks.Add(Task.Run(async () =>
                {
                    var productionPlans = await _productionPlanService.GetAll(item.Id);
                    int normOutput = 0;
                    foreach (var productionPlan in productionPlans)
                    {
                        normOutput += productionPlan.TargetOutput;
                    }
                    normOutput = productionPlans.Count > 0 ? normOutput : item.NormOutput;
                    var currentTimeOnly = TimeOnly.FromDateTime(DateTime.Now);
                    var currentDateOnly = DateOnly.FromDateTime(item.Date.Date);
                    dynamic trackOutput = new ExpandoObject();
                    trackOutput.Label = globalParams.Language == "en" && item.Detail.Name != null ? item.Detail.EnglishName : item.Detail.Name;
                    trackOutput.BackgroundColor = "#" + item.Detail.BackgroundColor;
                    trackOutput.BorderColor = "#" + item.Detail.BorderColor;
                    trackOutput.TargetOutput = normOutput;
                    double actualOutput = timeColumns.Sum(column =>
                    _buttonPressHistoryService.SumOutputByTime(item.Id, column.StartTime, column.EndTime, currentDateOnly).Result);
                    double targetByRealTime = date.Date < DateTime.Now.Date ? normOutput : await _timeColumnService.TargetActualBySeconds(lineId, normOutput, currentDateOnly);
                    double rate = normOutput != 0 ? actualOutput / normOutput * 100 : 0;
                    double rateByRealTime = targetByRealTime != 0 ? actualOutput / targetByRealTime * 100 : 0;
                    var color = await _colorOfProportionService.GetColorByRate(rate);
                    trackOutput.ActualOutput = actualOutput;
                    trackOutput.AchievedRate = normOutput != 0 ? $"{actualOutput}/{normOutput} ({rate:F2}%)" : "Chưa có mục tiêu";
                    trackOutput.TargetBorderColor = "#0ea5e9";
                    trackOutput.TargetBackgroundColor = "#0ea5e978";
                    trackOutput.BorderColor = $"#{color}";
                    trackOutput.BackgroundColor = $"#{color}78";
                    trackOutput.SerialNumber = item.SerialNumber;
                    trackOutput.ClusterSerialNumber = item.Cluster.SerialNumber;
                    trackOutput.AchievedRateByRealTime = targetByRealTime != 0 ? $"{actualOutput}/{targetByRealTime}({(int)Math.Ceiling(rateByRealTime)}%)" : "";
                    trackOutput.RateByRealTime = rateByRealTime;
                    trackOutput.TargetByRealTime = (int)Math.Round(targetByRealTime);
                    trackOutput.RateByRealTimeColor = "#" + await _colorOfProportionService.GetColorByRate(rateByRealTime);
                    trackOutputs.Add(trackOutput);
                }));
            }
            await Task.WhenAll(tasks);
            var orderedTrackOutputs = trackOutputs
                .OrderBy(x => ((IDictionary<string, object>)x)["ClusterSerialNumber"])
                .ThenBy(x => ((IDictionary<string, object>)x)["SerialNumber"])
                .ToList();
            _responseDto.Result = new
            {
                legends,
                nameChart = $"Biểu đồ năng xuất chuyền {lineId} - {date.Date.ToShortDateString()}",
                contentChart = "",
                details = globalParams.Language == "en" ? result.Select(x => x.Detail.EnglishName) : result.Select(x => x.Detail.Name),
                trackOutputs = orderedTrackOutputs
            };
            return Ok(_responseDto);
        }

        [Authorize]
        [HttpGet("interprise-output-table/{date}")]
        public async Task<IActionResult> EnterpriseOutputTable(DateTime date)
        {
            var userId = User.GetUserId();
            var lineIds = await _userLineService.GetLineIdsByUser(userId);
            var line = await _lineService.GetLines(lineIds);
            var enterpriseIds = line.Where(x => x.EnterpriseId.HasValue).Select(x => x.EnterpriseId.Value).Distinct().ToList();
            var enterprises = await _enterpriseService.GetEnterprisesByIds(enterpriseIds);
            var timeColumns = await _timeColumnService.GetAll(DateOnly.FromDateTime(date));
            foreach (var enterprise in enterprises)
            {
                var trackOutputs = new List<ExpandoObject>();
                var lineIdsByEnterpriseId = line.Where(x => x.EnterpriseId == enterprise.Id).Select(x => x.Id).ToList();
                var lastDetailsByLines = await _trackOutputService.GetLastDetailsByLines(lineIdsByEnterpriseId, date);
                var timeColumnsByLines = timeColumns.Where(x => lineIdsByEnterpriseId.Contains(x.LineId));
                foreach (var nameColumn in timeColumnsByLines.Select(x => x.NameColumn))
                {
                    //var output = await _buttonPressHistoryService.SumOutputByTime()
                }

                _responseDto.Result = timeColumnsByLines;
            }
            return Ok(_responseDto);
        }

        [Authorize]
        [HttpGet("output-table/{date}")]
        public async Task<IActionResult> OutputTable([FromQuery] LineOptionsParams lineOptionsParams, DateTime date)
        {
            var result = await _trackOutputService.GetChartLine(date);
            var lineIdsByResult = result.Select(x => x.Cluster.LineId).ToList();
            var lineIds = await _userLineService.GetLineIdsByUser(User.GetUserId());
            Enterprise enterprise = new Enterprise();
            if (lineOptionsParams.EnterpriseId != null && lineOptionsParams.EnterpriseId != 0)
            {
                var lineIdsByEnterprise = (await _lineService.GetLinesByEnterpriseId(lineOptionsParams.EnterpriseId)).Select(x => x.Id);
                lineIds = lineIds.Where(x => lineIdsByEnterprise.Contains(x)).ToList();
                enterprise = await _enterpriseService.GetById(lineOptionsParams.EnterpriseId.Value);
            }
            var timeColumns = await _timeColumnService.GetAll(DateOnly.FromDateTime(date));
            var trackOutputs = new List<ExpandoObject>();
            List<string> lineNames = new List<string>();

            var semaphore = new SemaphoreSlim(5);
            var tasks = new List<Task>();
            foreach (var lineId in lineIds)
            {
                var timeColumnsByLine = timeColumns.Where(x => x.LineId == lineId);
                if (!lineIdsByResult.Contains(lineId))
                {
                    continue;
                }
                tasks.Add(Task.Run(async () =>
                {

                    var line = await _lineService.Get(lineId);
                    var lastClusterId = await _trackOutputService.GetLastCluster(lineId, date);
                    var lastDetail = await _trackOutputService.GetLastDetail(lastClusterId, date);
                    var productionPlans = await _productionPlanService.GetAll(lastDetail.Id);
                    var user = await _userService.GetUserByIdAsync(lastDetail.UserId!);
                    var worker = await _workerService.GetAsync(lastDetail.WorkerId ?? 0);
                    var lineName = line.Name;
                    if (lineOptionsParams.Language == "en" && line.EnglishName != null)
                    {
                        lineName = line.EnglishName;
                    }
                    dynamic trackOutput = new ExpandoObject();
                    trackOutput.Id = lastDetail.Id;
                    trackOutput.Label = lineName;
                    trackOutput.EnterpriseName = enterprise.Id == 0 ? "" : (lineOptionsParams.Language == "en" && enterprise.EnglishName != null ? enterprise.EnglishName : enterprise.Name);
                    trackOutput.UserId = user != null ? user.Id : null;
                    trackOutput.FullName = user != null ? user.FullName : null;
                    trackOutput.UserCode = user != null ? user.UserCode : null;
                    trackOutput.WorkerId = worker != null ? worker.Id : (int?)null;
                    trackOutput.WorkerName = worker != null ? worker.FullName : null;
                    trackOutput.WorkerCode = worker != null ? worker.Code : null;
                    trackOutput.LineCode = line.SerialNumber;
                    trackOutput.Output = lastDetail.Output;
                    trackOutput.StartOutput = lastDetail.StartOutput;
                    trackOutput.SupplementOutput = lastDetail.SupplementOutput;
                    List<int> timeColumnOutputs = new List<int>();
                    int normOutput = 0;
                    var outputTheDayBefore = "";
                    var registrationNumber = "";
                    var totalPrice = "";
                    var revenues = "";
                    var orderCode = "";
                    var cumulative = "";
                    foreach (var productionPlan in productionPlans)
                    {
                        outputTheDayBefore += $"{productionPlan.OutputTheDayBefore} / {productionPlan.StartOutput} \n";
                        registrationNumber += $"{productionPlan.StartNumber} -> {productionPlan.EndNumber} = {productionPlan.TargetOutput} \n";
                        totalPrice += $"{productionPlan.Order.TotalPrice} \n";
                        revenues += $"{(int)Math.Ceiling(productionPlan.Order.TotalPrice * productionPlan.Output)} \n";
                        orderCode += $"{productionPlan.Order.Code} \n";
                        cumulative += $"{productionPlan.StartOutput + productionPlan.Output} \n";
                        normOutput += productionPlan.TargetOutput;
                    }
                    normOutput = productionPlans.Count > 0 ? normOutput : lastDetail.NormOutput;
                    trackOutput.TargetOutput = normOutput;
                    trackOutput.TotalPrice = totalPrice.Length > 0 ? totalPrice.Substring(0, totalPrice.Length - 2) : "";
                    trackOutput.Revenues = revenues.Length > 0 ? revenues.Substring(0, revenues.Length - 2) : "";
                    trackOutput.OrderCode = orderCode.Length > 0 ? orderCode.Substring(0, orderCode.Length - 2) : "";
                    trackOutput.Height = productionPlans.Count > 0 ? productionPlans.Count : 1;
                    trackOutput.OutputTheDayBefore = outputTheDayBefore.Length == 0 ? $"{lastDetail.Output} / {lastDetail.StartOutput}" :
                    outputTheDayBefore.Substring(0, outputTheDayBefore.Length - 2);
                    trackOutput.RegistrationNumber = registrationNumber.Length == 0 ? $"{lastDetail.StartNumber} -> {lastDetail.EndNumber} = {normOutput}" :
                    registrationNumber.Substring(0, registrationNumber.Length - 2);
                    var currentDateOnly = DateOnly.FromDateTime(lastDetail.Date.Date);
                    var currentTimeOnly = TimeOnly.FromDateTime(DateTime.Now);
                    //var columnTasks = new List<Task>();
                    List<TimeDifferencesDto> timeDifferences = new();
                    foreach (var column in timeColumnsByLine)
                    {
                        //columnTasks.Add(Task.Run(async () =>
                        //{
                        var start = lastDetail.Date.Add(column.StartTime.ToTimeSpan());
                        var end = lastDetail.Date.Add(column.EndTime.ToTimeSpan());

                        var timeDifferencesByTimeColumn = await _buttonPressHistoryService.GetTimeDifferences(lastDetail.Id, start, end);
                        var output = await _buttonPressHistoryService.SumOutputByTime(lastDetail.Id, column.StartTime, column.EndTime, currentDateOnly);
                        if (_timeColumnService.IsDateTimeInRange(currentDateOnly, column.StartTime, column.EndTime))
                        {
                            column.EndTime = currentTimeOnly;
                        }
                        var targetBySecond = await _timeColumnService.TargetBySeconds(line.Id, normOutput, column.TimeOff, column.StartTime, column.EndTime, currentDateOnly, column);
                        var rateBySeconds = targetBySecond == 0 ? 0 : (output / targetBySecond) * 100;
                        var color = await _colorOfProportionService.GetColorByRate(rateBySeconds);
                        var isPing = await _colorOfProportionService.CheckPing(rateBySeconds);
                        var seconds = (int)Math.Ceiling(_timeColumnService.SecondsPerProduct(column.StartTime, column.EndTime, output));
                        ((IDictionary<string, object>)trackOutput).Add(column.NameColumn, new { output, color = "#" + color, isPing, seconds });
                        timeColumnOutputs.Add(output);
                        timeDifferences.AddRange(timeDifferencesByTimeColumn);
                        //}));
                    }

                    timeDifferences = timeDifferences.Where(x => x.TimeDifferenceInSeconds != null).ToList();
                    //await Task.WhenAll(columnTasks);
                    double totalSeconds = await _timeColumnService.TotalSeconds(lineId, date);
                    double actualOutput = timeColumnOutputs.Sum(x => x);
                    double targetByRealTime = date.Date < DateTime.Now.Date ? normOutput : await _timeColumnService.TargetActualBySeconds(line.Id, normOutput, currentDateOnly);
                    double rate = normOutput != 0 ? actualOutput / normOutput * 100 : 0;
                    rate = double.IsNaN(rate) || double.IsInfinity(rate) ? 0 : rate;
                    double rateByRealTime = targetByRealTime != 0 ? actualOutput / targetByRealTime * 100 : 0;
                    var sam = normOutput == 0 ? 0 : (int)Math.Ceiling(totalSeconds / normOutput);
                    if (sam != 0)
                    {
                        var maxTimeDifferenceInSeconds = sam * 3;
                        foreach (var timeDifference in timeDifferences)
                        {
                            timeDifference.TimeDifferenceInSeconds = timeDifference.TimeDifferenceInSeconds > maxTimeDifferenceInSeconds ?
                            maxTimeDifferenceInSeconds : timeDifference.TimeDifferenceInSeconds;
                        }
                    }
                    trackOutput.ActualOutput = actualOutput;
                    trackOutput.Rate = $"{(int)Math.Round(rate)}%";
                    trackOutput.ActualOutputColor = "#" + await _colorOfProportionService.GetColorByRate(rate);
                    trackOutput.Cumulative = cumulative.Length > 0 ? cumulative.Substring(0, cumulative.Length - 2) : "";
                    trackOutput.TargetByRealTime = (int)Math.Round(targetByRealTime);
                    trackOutput.RateByRealTime = $"{(int)Math.Round(rateByRealTime)}%";
                    trackOutput.RateByRealTimeColor = "#" + await _colorOfProportionService.GetColorByRate(rateByRealTime);
                    trackOutput.PingRate = await _colorOfProportionService.CheckPing(rate);
                    trackOutput.PingRateByRealTime = await _colorOfProportionService.CheckPing(rateByRealTime);
                    trackOutput.PingTypeRate = await _colorOfProportionService.GetPingType(rate);
                    trackOutput.PingTypeRateByRealTime = await _colorOfProportionService.GetPingType(rateByRealTime);
                    trackOutput.TotalHours = totalSeconds / 3600;
                    trackOutput.ToTalSeconds = totalSeconds;
                    trackOutput.ProductivityPerHour = (int)Math.Ceiling(3600 / (totalSeconds / normOutput));
                    trackOutput.SecondsActualOutput = actualOutput == 0 ? 0 : (int)Math.Ceiling((await _timeColumnService.TotalSecondsUntilNow(lineId, currentDateOnly)) / actualOutput);
                    trackOutput.SecondsTarget = sam;

                    trackOutput.Min = (int)Math.Ceiling(timeDifferences.Min(x => x.TimeDifferenceInSeconds) ?? 0);
                    trackOutput.Max = (int)Math.Ceiling(timeDifferences.Max(x => x.TimeDifferenceInSeconds) ?? 0);
                    trackOutput.Avg = (int)Math.Ceiling(timeDifferences.Average(x => x.TimeDifferenceInSeconds) ?? 0);
                    trackOutputs.Add(trackOutput);
                    lineNames.Add(lineName);


                }));

            }
            await Task.WhenAll(tasks);

            var orderedTrackOutputs = trackOutputs
                .OrderBy(x => ((IDictionary<string, object>)x)["LineCode"])
                .ToList();

            _responseDto.Result = orderedTrackOutputs;
            return Ok(_responseDto);
        }

        [HttpGet("output-detail-in-line-table/{lineId}/{date}")]
        public async Task<IActionResult> OutputDetailInLineTable([FromQuery] GlobalParams globalParams, int lineId, DateTime date)
        {
            var result = await _trackOutputService.GetChartCluster(lineId, date);
            var timeColumns = await _timeColumnService.GetAll(lineId, DateOnly.FromDateTime(date));
            var trackOutputs = new List<ExpandoObject>();
            List<string> detailNames = new List<string>();

            var tasks = new List<Task>();
            foreach (var item in result)
            {
                tasks.Add(Task.Run(async () =>
                {
                    var productionPlans = await _productionPlanService.GetAll(item.Id);
                    int normOutput = 0;
                    var outputTheDayBefore = "";
                    var registrationNumber = "";
                    var totalPrice = "";
                    var revenues = "";
                    var orderCode = "";
                    var cumulative = "";
                    foreach (var productionPlan in productionPlans)
                    {
                        outputTheDayBefore += $"{productionPlan.OutputTheDayBefore} / {productionPlan.StartOutput} \n";
                        registrationNumber += $"{productionPlan.StartNumber} -> {productionPlan.EndNumber} = {productionPlan.TargetOutput} \n";
                        totalPrice += $"{productionPlan.Order.TotalPrice} \n";
                        revenues += $"{(int)Math.Ceiling(productionPlan.Order.TotalPrice * productionPlan.Output)} \n";
                        orderCode += $"{productionPlan.Order.Code} \n";
                        cumulative += $"{productionPlan.StartOutput + productionPlan.Output} \n";
                        normOutput += productionPlan.TargetOutput;
                    }
                    string clusterName = item.Cluster.Name;
                    string detailName = item.Detail.Name;
                    if (globalParams.Language == "en")
                    {
                        clusterName = item.Cluster.EnglishName != null ? item.Cluster.EnglishName : clusterName;
                        detailName = item.Detail.EnglishName != null ? item.Detail.EnglishName : detailName;
                    }
                    normOutput = productionPlans.Count > 0 ? normOutput : item.NormOutput;
                    var user = await _userService.GetUserByIdAsync(item.UserId!);
                    var worker = await _workerService.GetAsync(item.WorkerId ?? 0);

                    dynamic trackOutput = new ExpandoObject();
                    trackOutput.Id = item.Id;
                    trackOutput.UserId = user != null ? user.Id : null;
                    trackOutput.FullName = user != null ? user.FullName : null;
                    trackOutput.UserCode = user != null ? user.UserCode : null;
                    trackOutput.WorkerId = worker != null ? worker.Id : (int?)null;
                    trackOutput.WorkerName = worker != null ? worker.FullName : null;
                    trackOutput.WorkerCode = worker != null ? worker.Code : null;
                    trackOutput.ClusterName = clusterName;
                    trackOutput.ClusterSerialNumber = item.Cluster.SerialNumber;
                    trackOutput.SerialNumber = item.SerialNumber;
                    trackOutput.Label = detailName;
                    trackOutput.Output = item.Output;
                    trackOutput.StartOutput = item.StartOutput;
                    trackOutput.TargetOutput = normOutput;
                    trackOutput.Height = 1;
                    trackOutput.TotalPrice = totalPrice.Length > 0 ? totalPrice.Substring(0, totalPrice.Length - 2) : "";
                    trackOutput.Revenues = revenues.Length > 0 ? revenues.Substring(0, revenues.Length - 2) : "";
                    trackOutput.OrderCode = orderCode.Length > 0 ? orderCode.Substring(0, orderCode.Length - 2) : "";
                    trackOutput.OutputTheDayBefore = outputTheDayBefore.Length == 0 ? $"{item.Output} / {item.StartOutput}" :
                    outputTheDayBefore.Substring(0, outputTheDayBefore.Length - 2);
                    trackOutput.RegistrationNumber = registrationNumber.Length == 0 ? $"{item.StartNumber} -> {item.EndNumber} = {normOutput}" :
                    registrationNumber.Substring(0, registrationNumber.Length - 2);

                    List<int> timeColumnOutputs = new List<int>();

                    var currentDateOnly = DateOnly.FromDateTime(item.Date.Date);
                    var currentTimeOnly = TimeOnly.FromDateTime(DateTime.Now);
                    //var columnTasks = new List<Task>();
                    List<TimeDifferencesDto> timeDifferences = new();

                    foreach (var column in timeColumns)
                    {
                        //columnTasks.Add(Task.Run(async () =>
                        //{
                        var start = item.Date.Add(column.StartTime.ToTimeSpan());
                        var end = item.Date.Add(column.EndTime.ToTimeSpan());

                        var timeDifferencesByTimeColumn = await _buttonPressHistoryService.GetTimeDifferences(item.Id, start, end);
                        var output = await _buttonPressHistoryService.SumOutputByTime(item.Id, column.StartTime, column.EndTime, currentDateOnly);
                        if (_timeColumnService.IsDateTimeInRange(currentDateOnly, column.StartTime, column.EndTime))
                        {
                            column.EndTime = currentTimeOnly;
                        }
                        var tagetBySeconds = await _timeColumnService.TargetBySeconds(lineId, normOutput, column.TimeOff, column.StartTime, column.EndTime, currentDateOnly, column);
                        var rateBySeconds = tagetBySeconds == 0 ? 0 : (output / tagetBySeconds) * 100;
                        var color = await _colorOfProportionService.GetColorByRate(rateBySeconds);
                        var isPing = await _colorOfProportionService.CheckPing(rateBySeconds);
                        var seconds = (int)Math.Ceiling(_timeColumnService.SecondsPerProduct(column.StartTime, column.EndTime, output));
                        ((IDictionary<string, object>)trackOutput).Add(column.NameColumn, new { output, color = "#" + color, isPing, seconds });
                        timeColumnOutputs.Add(output);
                        timeDifferences.AddRange(timeDifferencesByTimeColumn);
                        //}));
                    }
                    //await Task.WhenAll(columnTasks);
                    timeDifferences = timeDifferences.Where(x => x.TimeDifferenceInSeconds != null).ToList();
                    double totalSeconds = await _timeColumnService.TotalSeconds(lineId, date);

                    double actualOutput = timeColumnOutputs.Sum(x => x);
                    double targetByRealTime = date.Date < DateTime.Now.Date ? normOutput : await _timeColumnService.TargetActualBySeconds(lineId, normOutput, DateOnly.FromDateTime(date));
                    trackOutput.ActualOutput = actualOutput;
                    double rate = normOutput != 0 ? actualOutput / normOutput * 100 : 0;
                    double rateByRealTime = targetByRealTime != 0 ? actualOutput / targetByRealTime * 100 : 0;
                    double secondsActualOutput = date.Date == DateTime.Now.Date ?
                        (actualOutput != 0 ? (await _timeColumnService.TotalSecondsUntilNow(lineId, currentDateOnly)) / actualOutput : 0) :
                        (actualOutput != 0 ? await _timeColumnService.TotalSeconds(lineId, date) / actualOutput : 0);
                    var sam = normOutput == 0 ? 0 : (int)Math.Ceiling(totalSeconds / normOutput);
                    if (sam != 0)
                    {
                        var maxTimeDifferenceInSeconds = sam * 3;
                        foreach (var timeDifference in timeDifferences)
                        {
                            timeDifference.TimeDifferenceInSeconds = timeDifference.TimeDifferenceInSeconds > maxTimeDifferenceInSeconds ?
                            maxTimeDifferenceInSeconds : timeDifference.TimeDifferenceInSeconds;
                        }
                    }
                    trackOutput.Rate = $"{(int)Math.Round(rate)}%";
                    trackOutput.ActualOutputColor = "#" + await _colorOfProportionService.GetColorByRate(rate);
                    trackOutput.Cumulative = cumulative.Length > 0 ? cumulative.Substring(0, cumulative.Length - 2) : "";
                    trackOutput.TargetByRealTime = (int)Math.Round(targetByRealTime);
                    trackOutput.RateByRealTime = $"{(int)Math.Round(rateByRealTime)}%";
                    trackOutput.RateByRealTimeColor = "#" + await _colorOfProportionService.GetColorByRate(rateByRealTime);
                    trackOutput.PingRate = await _colorOfProportionService.CheckPing(rate);
                    trackOutput.PingRateByRealTime = await _colorOfProportionService.CheckPing(rateByRealTime);
                    trackOutput.PingTypeRate = await _colorOfProportionService.GetPingType(rate);
                    trackOutput.PingTypeRateByRealTime = await _colorOfProportionService.GetPingType(rateByRealTime);
                    trackOutput.TotalHours = totalSeconds / 3600;
                    trackOutput.TotalSeconds = totalSeconds;
                    trackOutput.ProductivityPerHour = (int)Math.Ceiling(3600 / (totalSeconds / normOutput));
                    trackOutput.SecondsActualOutput = (int)Math.Ceiling(secondsActualOutput);
                    trackOutput.SecondsTarget = sam;

                    trackOutput.Min = (int)Math.Ceiling(timeDifferences.Min(x => x.TimeDifferenceInSeconds) ?? 0);
                    trackOutput.Max = (int)Math.Ceiling(timeDifferences.Max(x => x.TimeDifferenceInSeconds) ?? 0);
                    trackOutput.Avg = (int)Math.Ceiling(timeDifferences.Average(x => x.TimeDifferenceInSeconds) ?? 0);
                    trackOutputs.Add(trackOutput);
                    detailNames.Add(detailName);
                }));

            }
            await Task.WhenAll(tasks);

            var orderedTrackOutputs = trackOutputs
                .OrderBy(x => ((IDictionary<string, object>)x)["ClusterSerialNumber"])
                .ThenBy(x => ((IDictionary<string, object>)x)["SerialNumber"])
                .ToList();

            _responseDto.Result = orderedTrackOutputs;
            return Ok(_responseDto);
        }

        [Authorize]
        [HttpGet("all-line-chart-by-month/{month}/{year}")]
        public async Task<IActionResult> AllLineChart([FromQuery] GlobalParams globalParams, int month, int year)
        {
            var lineIds = await _userLineService.GetLineIdsByUser(User.GetUserId());
            var lines = await _lineService.GetLines(lineIds);
            var trackOutputs = await _trackOutputService.GetChartByMonth(month, year);
            var result = new List<ExpandoObject>();
            List<Task> lineTasks = new List<Task>();
            foreach (var line in lines)
            {
                lineTasks.Add(Task.Run(async () =>
                {
                    var lineName = line.Name;
                    if (globalParams.Language == "en")
                    {
                        lineName = line.EnglishName != null ? line.EnglishName : line.Name;
                    }
                    var lineChart = await AllLineChartByMonth(line.Id, month, year);
                    dynamic item = new ExpandoObject();
                    item.Name = lineName;
                    item.SerialNumber = line.SerialNumber;
                    item.LineChart = lineChart;
                    item.BorderColor = $"#{line.BorderColor}";
                    item.BackgroundColor = $"#{line.BackgroundColor}";
                    result.Add(item);
                }));
            }
            await Task.WhenAll(lineTasks);
            var orderedTrackOutputs = result
                .OrderBy(x => ((IDictionary<string, object>)x)["SerialNumber"])
                .ToList();
            _responseDto.Result = orderedTrackOutputs;
            return Ok(_responseDto);
        }

        [HttpGet("line-chart-by-month/{lineId}/{month}/{year}")]
        public async Task<IActionResult> LineChartByMonth(int lineId, int month, int year)
        {
            var result = await _trackOutputService.GetChartLineByMonth(lineId, month, year);
            var days = result.OrderBy(x => x.Date).Select(x => x.Date).Distinct().ToList();
            var timeColumns = await _timeColumnService.GetAll(lineId, DateOnly.FromDateTime(days.FirstOrDefault()));
            var line = await _lineService.Get(lineId);
            var trackOutputs = new List<ExpandoObject>();
            List<Task> tasks = new List<Task>();
            foreach (var day in days)
            {
                tasks.Add(Task.Run(async () =>
                {
                    var lastClusterId = await _trackOutputService.GetLastCluster(lineId, day);
                    var lastDetail = await _trackOutputService.GetLastDetail(lastClusterId, day);

                    var productionPlans = await _productionPlanService.GetAll(lastDetail.Id);
                    var targetOutput = 0;
                    if (productionPlans.Any())
                    {
                        targetOutput = productionPlans.Max(x => x.TargetOutput);
                    }

                    dynamic trackOutput = new ExpandoObject();
                    trackOutput.Label = $"{day.Day}/{day.Month}";
                    trackOutput.SerialNumber = day;
                    List<int> timeColumnOutputs = new List<int>();
                    List<Task> columnTasks = new List<Task>();
                    foreach (var column in timeColumns)
                    {
                        columnTasks.Add(Task.Run(async () =>
                        {
                            var output = await _buttonPressHistoryService.SumOutputByTime(lastDetail.Id, column.StartTime, column.EndTime, DateOnly.FromDateTime(lastDetail.Date.Date));
                            timeColumnOutputs.Add(output);
                        }));
                    }
                    await Task.WhenAll(columnTasks);
                    double actualOutput = timeColumnOutputs.Sum(x => x);
                    trackOutput.Rate = targetOutput != 0 ? (int)(actualOutput / targetOutput * 100) : 0;
                    trackOutput.RateLabel = targetOutput != 0 ? $"{actualOutput / targetOutput * 100:F2}%" : "Chưa có mục tiêu";
                    trackOutputs.Add(trackOutput);
                }));
            }
            await Task.WhenAll(tasks);
            var orderedTrackOutputs = trackOutputs
                .OrderBy(x => ((IDictionary<string, object>)x)["SerialNumber"])
                .ToList();
            _responseDto.Result = new { trackOutputs = orderedTrackOutputs, backgroundColor = $"#{line.BackgroundColor}", borderColor = $"#{line.BorderColor}" };
            return Ok(_responseDto);
        }

        private async Task<object> AllLineChartByMonth(int lineId, int month, int year)
        {
            var result = await _trackOutputService.GetChartByMonth(month, year);
            var days = result.OrderBy(x => x.Date).Select(x => x.Date).Distinct().ToList();
            var timeColumns = await _timeColumnService.GetAll(lineId, DateOnly.FromDateTime(days.FirstOrDefault()));
            var line = await _lineService.Get(lineId);
            var trackOutputs = new List<ExpandoObject>();
            List<Task> tasks = new List<Task>();
            foreach (var day in days)
            {
                tasks.Add(Task.Run(async () =>
                {

                    var lastClusterId = await _trackOutputService.GetLastCluster(lineId, day);
                    if (lastClusterId != 0)
                    {

                        var lastDetail = await _trackOutputService.GetLastDetail(lastClusterId, day);
                        var productionPlans = await _productionPlanService.GetAll(lastDetail.Id);
                        int normOutput = 0;
                        foreach (var productionPlan in productionPlans)
                        {
                            normOutput += productionPlan.TargetOutput;
                        }
                        normOutput = productionPlans.Count() > 0 ? normOutput : lastDetail.NormOutput;
                        dynamic trackOutput = new ExpandoObject();
                        trackOutput.Label = $"{day.Day}/{day.Month}";
                        trackOutput.SerialNumber = day;
                        List<int> timeColumnOutputs = new List<int>();
                        List<Task> columnTasks = new List<Task>();
                        foreach (var column in timeColumns)
                        {
                            columnTasks.Add(Task.Run(async () =>
                            {
                                var output = await _buttonPressHistoryService.SumOutputByTime(lastDetail.Id, column.StartTime, column.EndTime, DateOnly.FromDateTime(lastDetail.Date.Date));
                                timeColumnOutputs.Add(output);
                            }));
                        }
                        await Task.WhenAll(columnTasks);
                        double actualOutput = timeColumnOutputs.Sum(x => x);
                        trackOutput.NormOutput = normOutput;
                        trackOutput.ActualOutput = actualOutput;
                        trackOutput.Rate = normOutput != 0 ? (int)(actualOutput / normOutput * 100) : 0;
                        trackOutput.RateLabel = normOutput != 0 ? $"{actualOutput / normOutput * 100:F2}%" : "Chưa có mục tiêu";
                        trackOutputs.Add(trackOutput);
                    }
                    else
                    {
                        dynamic trackOutput = new ExpandoObject();
                        trackOutput.Label = $"{day.Day}/{day.Month}";
                        trackOutput.SerialNumber = day;
                        trackOutput.NormOutput = -1;
                        trackOutput.ActualOutput = -1;
                        trackOutput.Rate = 0;
                        trackOutput.RateLabel = "Chưa có mục tiêu";
                        trackOutputs.Add(trackOutput);
                    }
                }));
            }
            await Task.WhenAll(tasks);
            var orderedTrackOutputs = trackOutputs
                .OrderBy(x => ((IDictionary<string, object>)x)["SerialNumber"])
                .ToList();
            return new { trackOutputs = orderedTrackOutputs };
        }

        [HttpGet("line-chart/{date}")]
        public async Task<IActionResult> LineChart(DateTime date)
        {
            var result = await _trackOutputService.GetChartLine(date);
            var lineIds = result.Select(x => x.Cluster.LineId).Distinct().ToList();
            var timeColumns = await _timeColumnService.GetAll(DateOnly.FromDateTime(date));
            var trackOutputs = new List<ExpandoObject>();

            foreach (var lineId in lineIds)
            {
                var resultLine = result.Where(x => x.Cluster.LineId == lineId).ToList();
                var timeColumnsByLine = timeColumns.Where(x => x.LineId == lineId);
                var line = await _lineService.Get(lineId);
                var lastCluster = await _clusterService.GetLastCluster(lineId);
                var lastDetail = await _trackOutputService.GetLastDetail(lastCluster.Id, date);
                dynamic trackOutput = new ExpandoObject();
                trackOutput.Label = line.Name;
                trackOutput.LineCode = line.SerialNumber;
                trackOutput.BackgroundColor = "#" + line.BackgroundColor;
                trackOutput.BorderColor = "#" + line.BorderColor;
                trackOutput.TargetOutput = lastDetail.NormOutput;
                List<int> timeColumnOutputs = new List<int>();
                foreach (var column in timeColumnsByLine)
                {
                    var output = await _buttonPressHistoryService.SumOutputByTime(lastDetail.Id, column.StartTime, column.EndTime, DateOnly.FromDateTime(lastDetail.Date.Date));

                    // Thêm output vào danh sách timeColumnOutputs
                    timeColumnOutputs.Add(output);
                }
                // Thêm mảng các giá trị output vào trackOutput
                ((IDictionary<string, object>)trackOutput).Add("TimeColumnOutputs", timeColumnOutputs);
                trackOutputs.Add(trackOutput);
            }

            _responseDto.Result = new { timeColumns = timeColumns.Select(x => x.NameColumn), trackOutputs };
            return Ok(_responseDto);
        }

        [Authorize]
        [HttpGet("detail-all-line-chart/{date}")]
        public async Task<IActionResult> DetailAllLineChart([FromQuery] GlobalParams globalParams, DateTime date)
        {
            var result = await _trackOutputService.GetChartLine(date);
            var timeColumns = await _timeColumnService.GetAll(DateOnly.FromDateTime(date));
            var trackOutputs = new List<ExpandoObject>();
            var lineIds = await _userLineService.GetLineIdsByUser(User.GetUserId());
            var lines = await _lineService.GetLines(lineIds);
            var detailNames = globalParams.Language == "en" ?
                result.Select(x => x.Detail.EnglishName == null ? x.Detail.Name : x.Detail.EnglishName).Distinct().ToList() :
                result.Select(x => x.Detail.Name).Distinct().ToList();

            var detailLabels = detailNames.Select((name, index) => new { Name = name, Label = index + 1 }).ToList();
            var yAxisMax = 0;
            var yAxisMaxSeconds = 0;


            List<Task> tasks = new List<Task>();
            foreach (var line in lines)
            {
                tasks.Add(Task.Run(async () =>
                {
                    var timeColumnsByLine = timeColumns.Where(x => x.LineId == line.Id);
                    var details = await _trackOutputService.GetChartCluster(line.Id, date);
                    var lastClusterId = await _trackOutputService.GetLastCluster(line.Id, date);
                    var lastDetail = await _trackOutputService.GetLastDetail(lastClusterId, date);
                    dynamic trackOutput = new ExpandoObject();
                    var target = lastDetail.NormOutput;
                    var tagetSeconds = lastDetail.NormOutput == 0 ? 0 : (int)Math.Ceiling((double)await _timeColumnService.TotalSeconds(line.Id, date) / lastDetail.NormOutput);
                    trackOutput.lineName = line.Name;
                    trackOutput.lineCode = line.SerialNumber;
                    //trackOutput.target = target;
                    trackOutput.targetSeconds = tagetSeconds;

                    var productionPlans = await _productionPlanService.GetAll(lastDetail.Id);
                    var targetOutput = 0;
                    if (productionPlans.Any())
                    {
                        targetOutput = productionPlans.Max(x => x.TargetOutput);
                    }
                    trackOutput.target = targetOutput;
                    if (targetOutput > yAxisMax)
                    {
                        yAxisMax = targetOutput;
                    }
                    if (tagetSeconds > yAxisMaxSeconds)
                    {
                        yAxisMaxSeconds = tagetSeconds;
                    }
                    List<DetailChartDto> listDetails = new List<DetailChartDto>();

                    List<Task> detailTasks = new List<Task>();
                    foreach (var detailInfo in detailLabels)
                    {
                        detailTasks.Add(Task.Run(async () =>
                        {

                            var detailName = detailInfo.Name;
                            var label = detailInfo.Label;

                            var detail = details.FirstOrDefault(d => d.Detail.Name == detailName);
                            if (detail != null)
                            {
                                List<int> timeColumnOutputs = new List<int>();
                                List<Task> columnTasks = new List<Task>();
                                List<TimeDifferencesDto> timeDifferences = new();
                                foreach (var column in timeColumnsByLine)
                                {
                                    var start = detail.Date.Add(column.StartTime.ToTimeSpan());
                                    var end = detail.Date.Add(column.EndTime.ToTimeSpan());

                                    var timeDifferencesByTimeColumn = await _buttonPressHistoryService.GetTimeDifferences(detail.Id, start, end);
                                    columnTasks.Add(Task.Run(async () =>
                                    {
                                        var output = await _buttonPressHistoryService.SumOutputByTime(detail.Id, column.StartTime, column.EndTime, DateOnly.FromDateTime(detail.Date.Date));
                                        if (_timeColumnService.IsDateTimeInRange(DateOnly.FromDateTime(detail.Date), column.StartTime, column.EndTime))
                                        {
                                            column.EndTime = TimeOnly.FromDateTime(DateTime.Now);
                                        }
                                        var targetBySeconds = await _timeColumnService.TargetBySeconds(line.Id, detail.NormOutput, column.TimeOff, column.StartTime, column.EndTime, DateOnly.FromDateTime(date), column);
                                        timeColumnOutputs.Add(output);
                                        timeDifferences.AddRange(timeDifferencesByTimeColumn);
                                    }));
                                }
                                timeDifferences = timeDifferences.Where(x => x.TimeDifferenceInSeconds != null).ToList();
                                var avg = (int)Math.Ceiling(timeDifferences.Average(x => x.TimeDifferenceInSeconds) ?? 0);
                                await Task.WhenAll(columnTasks);
                                double actualOutput = timeColumnOutputs.Sum(x => x);
                                double targetByRealTime = date.Date < DateTime.Now ? detail.NormOutput : await _timeColumnService.TargetActualBySeconds(line.Id, detail.NormOutput, DateOnly.FromDateTime(date));
                                double rate = detail.NormOutput != 0 ? actualOutput / detail.NormOutput * 100 : 0;
                                double rateByRealTime = detail.NormOutput != 0 ? actualOutput / targetByRealTime * 100 : 0;

                                var listDetailItem = new DetailChartDto
                                {
                                    Label = label,
                                    Name = detailName,
                                    DetailCode = detail.Detail.DetailCode,
                                    BackgroundColor = "#" + line.BackgroundColor,
                                    BorderColor = "#" + line.BorderColor,
                                    TargetOutput = detail.NormOutput,
                                    ActualOutput = actualOutput,
                                    ActualSeconds = avg
                                };
                                listDetails.Add(listDetailItem);
                            }
                            else
                            {
                                var dt = await _detailService.Get(detailName);
                                // Chi tiết không có trong chuyền, thêm mục trống hoặc mặc định
                                listDetails.Add(new DetailChartDto
                                {
                                    Label = label,
                                    Name = detailName,
                                    DetailCode = dt.DetailCode,
                                    BackgroundColor = $"#{line.BackgroundColor}", // Màu nền mặc định
                                    BorderColor = $"#{line.BorderColor}", // Màu viền mặc định
                                    TargetOutput = null,
                                    ActualOutput = null,
                                    ActualSeconds = null
                                });
                            }
                        }));
                    }
                    await Task.WhenAll(detailTasks);
                    listDetails = listDetails.OrderBy(x => x.Label).ToList();
                    trackOutput.detailsInLine = listDetails;
                    trackOutputs.Add(trackOutput);
                }));
            }
            await Task.WhenAll(tasks);
            var orderedTrackOutputs = trackOutputs
                .OrderBy(x => ((IDictionary<string, object>)x)["lineCode"])
                .ToList();
            _responseDto.Result = new { detailNames, trackOutputs = orderedTrackOutputs, yAxisMax, yAxisMaxSeconds };
            return Ok(_responseDto);
        }

        [HttpGet("detai-in-line-chart/{lineId}/{date}")]
        public async Task<IActionResult> DetailInLineChart([FromQuery] GlobalParams globalParams, int lineId, DateTime date)
        {
            var result = await _trackOutputService.GetChartCluster(lineId, date);
            var timeColumns = await _timeColumnService.GetAll(lineId, DateOnly.FromDateTime(date));
            var trackOutputs = new List<ExpandoObject>();
            var lastClusterId = await _trackOutputService.GetLastCluster(lineId, date);
            var lastDetail = await _trackOutputService.GetLastDetail(lastClusterId, date);
            var target = new List<int>();
            var targetSeconds = new List<int>();
            List<Task> tasks = new List<Task>();

            foreach (var item in result)
            {
                tasks.Add(Task.Run(async () =>
                {
                    dynamic trackOutput = new ExpandoObject();
                    var productionPlans = await _productionPlanService.GetAll(item.Id);
                    int normOutput = 0;
                    foreach (var productionPlan in productionPlans)
                    {
                        normOutput += productionPlan.TargetOutput;
                    }
                    normOutput = productionPlans.Count == 0 ? item.NormOutput : normOutput;
                    trackOutput.Label = globalParams.Language == "en" && item.Detail.EnglishName != null ? item.Detail.EnglishName : item.Detail.Name;
                    trackOutput.DetailCode = item.Detail.DetailCode;
                    trackOutput.BackgroundColor = "#" + item.Detail.BackgroundColor;
                    trackOutput.BorderColor = "#" + item.Detail.BorderColor;
                    trackOutput.TargetOutput = normOutput;
                    trackOutput.ClusterSerialNumber = item.Cluster.SerialNumber;
                    trackOutput.SerialNumber = item.SerialNumber;
                    List<int> timeColumnOutputs = new List<int>();
                    List<int> targetOutputs = new List<int>();
                    List<int> timeColumnSeconds = new();
                    double totalSeconds = await _timeColumnService.TotalSeconds(lineId, date);
                    foreach (var column in timeColumns)
                    {
                        var start = item.Date.Add(column.StartTime.ToTimeSpan());
                        var end = item.Date.Add(column.EndTime.ToTimeSpan());

                        var timeDifferencesByTimeColumn = await _buttonPressHistoryService.GetTimeDifferences(item.Id, start, end);
                        timeDifferencesByTimeColumn = timeDifferencesByTimeColumn.Where(x => x.TimeDifferenceInSeconds != null).ToList();

                        var output = await _buttonPressHistoryService.SumOutputByTime(item.Id, column.StartTime, column.EndTime, DateOnly.FromDateTime(item.Date.Date));
                        if (_timeColumnService.IsDateTimeInRange(DateOnly.FromDateTime(item.Date), column.StartTime, column.EndTime))
                        {
                            column.EndTime = TimeOnly.FromDateTime(DateTime.Now);
                        }
                        if (item.Date.Date.Add(column.StartTime.ToTimeSpan()) > DateTime.Now)
                        {
                            normOutput = 0;
                        }

                        var targetBySeconds = await _timeColumnService.TargetBySeconds(lineId, normOutput, column.TimeOff, column.StartTime, column.EndTime, DateOnly.FromDateTime(date), column);
                        timeColumnOutputs.Add(output);

                        var sam = normOutput == 0 ? 0 : (int)Math.Ceiling(totalSeconds / normOutput);
                        if (sam != 0)
                        {
                            var maxTimeDifferenceInSeconds = sam * 3;
                            foreach (var timeDifference in timeDifferencesByTimeColumn)
                            {
                                timeDifference.TimeDifferenceInSeconds = timeDifference.TimeDifferenceInSeconds > maxTimeDifferenceInSeconds ?
                                maxTimeDifferenceInSeconds : timeDifference.TimeDifferenceInSeconds;
                            }
                        }
                        //var agvByTimeColumn = timeDifferencesByTimeColumn.Average(x => x.TimeDifferenceInSeconds) ?? 0;
                        var seconds = (int)Math.Ceiling(_timeColumnService.SecondsPerProduct(column.StartTime, column.EndTime, output));
                        timeColumnSeconds.Add(seconds);
                        if (lastDetail.Id == item.Id)
                        {
                            target.Add((int)Math.Ceiling(targetBySeconds));
                            targetSeconds.Add(sam);
                        }
                    }
                    ((IDictionary<string, object>)trackOutput).Add("TimeColumnOutputs", timeColumnOutputs);
                    ((IDictionary<string, object>)trackOutput).Add("TimeColumnSeconds", timeColumnSeconds);

                    trackOutputs.Add(trackOutput);
                }));
            }
            await Task.WhenAll(tasks);

            var orderedTrackOutputs = trackOutputs
                .OrderBy(x => ((IDictionary<string, object>)x)["ClusterSerialNumber"])
                .ThenBy(x => ((IDictionary<string, object>)x)["SerialNumber"])
                .ToList();

            _responseDto.Result = new { timeColumns = timeColumns.Select(x => x.NameColumn), target, targetSeconds, trackOutputs = orderedTrackOutputs };
            return Ok(_responseDto);
        }

        [HttpGet("one-detail-chart/{trackOutputId}")]
        public async Task<IActionResult> OneDetailChart([FromQuery] GlobalParams globalParams, long trackOutputId)
        {
            var result = await _trackOutputService.Get(trackOutputId);
            var detail = await _detailService.Get(result.DetailId);
            var cluster = await _clusterService.Get(result.ClusterId);
            var timeColumns = await _timeColumnService.GetAll(cluster.LineId, DateOnly.FromDateTime(result.Date));
            var trackOutputs = new List<ExpandoObject>();
            dynamic trackOutput = new ExpandoObject();
            trackOutput.Label = globalParams.Language == "en" && detail.EnglishName != null ? detail.EnglishName : detail.Name;
            trackOutput.DetailCode = detail.DetailCode;
            trackOutput.BackgroundColor = "#" + detail.BackgroundColor;
            trackOutput.BorderColor = "#" + detail.BorderColor;
            trackOutput.TargetOutput = result.NormOutput;
            List<int> timeColumnSeconds = new();
            List<int> timeColumnOutputs = new List<int>();
            var target = new List<int>();
            List<int> targetOutputs = new List<int>();
            foreach (var column in timeColumns)
            {
                var start = result.Date.Add(column.StartTime.ToTimeSpan());
                var end = result.Date.Add(column.EndTime.ToTimeSpan());

                var timeDifferencesByTimeColumn = await _buttonPressHistoryService.GetTimeDifferences(trackOutputId, start, end);
                timeDifferencesByTimeColumn = timeDifferencesByTimeColumn.Where(x => x.TimeDifferenceInSeconds != null).ToList();
                var output = await _buttonPressHistoryService.SumOutputByTime(result.Id, column.StartTime, column.EndTime, DateOnly.FromDateTime(result.Date.Date));
                if (_timeColumnService.IsDateTimeInRange(DateOnly.FromDateTime(result.Date), column.StartTime, column.EndTime))
                {
                    column.EndTime = TimeOnly.FromDateTime(DateTime.Now);
                }
                if (result.Date.Date.Add(column.StartTime.ToTimeSpan()) > DateTime.Now)
                {
                    result.NormOutput = 0;
                }


                var targetBySeconds = await _timeColumnService.TargetBySeconds(cluster.LineId, result.NormOutput, column.TimeOff, column.StartTime, column.EndTime, DateOnly.FromDateTime(result.Date.Date), column);
                timeColumnOutputs.Add(output);
                targetOutputs.Add((int)Math.Round(targetBySeconds));
                target = targetOutputs;
                var agvByTimeColumn = timeDifferencesByTimeColumn.Average(x => x.TimeDifferenceInSeconds) ?? 0;
                timeColumnSeconds.Add((int)Math.Ceiling(agvByTimeColumn));
            }
            ((IDictionary<string, object>)trackOutput).Add("TimeColumnOutputs", timeColumnOutputs);
            ((IDictionary<string, object>)trackOutput).Add("TimeColumnSeconds", timeColumnSeconds);

            trackOutputs.Add(trackOutput);
            _responseDto.Result = new { timeColumns = timeColumns.Select(x => x.NameColumn), target, trackOutputs };
            return Ok(_responseDto);
        }

        [HttpGet("detail-in-date/{clusterId}/{date}")]
        public async Task<IActionResult> DetailInDate([FromQuery] GlobalParams globalParams, int clusterId, DateTime date)
        {
            var result = await _trackOutputService.GetChartDetail(clusterId, date);
            var details = result.Select(x => x.Detail).ToList();
            details.Add(new DetailDto
            {
                Id = 0,
                DetailCode = "CT0",
                Name = "Select All"
            });
            if (globalParams.Language == "en")
            {
                foreach (var item in details)
                {
                    item.Name = item.EnglishName != null ? item.EnglishName : item.Name;
                }
            }
            _responseDto.Result = details.OrderBy(x => x.Id);
            return Ok(_responseDto);
        }

        [HttpGet("detail-in-line-for-day/{lineId}/{date}")]
        public async Task<IActionResult> DetailInLine([FromQuery] GlobalParams globalParams, int lineId, DateTime date)
        {
            var result = await _trackOutputService.GetChartCluster(lineId, date);
            //var details = result.Select(x => x.Detail).ToList();
            var details = result.Select(d => new
            {
                Id = d.Detail.Id,
                TrackOutputId = d.Id,
                DetailCode = d.Detail.DetailCode,
                Name = globalParams.Language == "en" && d.Detail.EnglishName != null ? d.Detail.EnglishName : d.Detail.Name,
            }).ToList();
            details.Add((new
            {
                Id = 0,
                TrackOutputId = (long)0,
                DetailCode = "CT0",
                Name = "Select All"
            })!);
            _responseDto.Result = details.OrderBy(x => x.Id);
            return Ok(_responseDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            var result = await _trackOutputService.Get(id);
            if (result == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }

            _responseDto.Result = _mapper.Map<TrackOutputDto>(result);
            return Ok(_responseDto);
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPost("promulgate")]
        public async Task<IActionResult> Promulgate([FromBody] PromulgateDto promulgateDto)
        {
            var clusterDiagram = await _clusterDiagramService.Get(promulgateDto.ClusterDiagramId);
            var clusterDiagramDetails = await _clusterDiagramDetailService.GetByClusterDiagramId(promulgateDto.ClusterDiagramId);
            var date = promulgateDto.Date ?? DateTime.Now.Date;
            if (clusterDiagram == null || clusterDiagramDetails == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = clusterDiagram == null ? "Sơ đồ cụm ko tồn tại" : "Chưa có chi tiết nào trong sơ đồ cụm";
                return NotFound(_responseDto);
            }

            foreach (var clusterDiagramDetail in clusterDiagramDetails)
            {
                if (!await _trackOutputService.CheckDetail(clusterDiagram.ClusterId, clusterDiagramDetail.DetailId, date))
                {
                    _trackOutputService.Add(new TrackOutput
                    {
                        SerialNumber = clusterDiagramDetail.SerialNumber,
                        ClusterId = clusterDiagram.ClusterId,
                        ClusterDiagramId = clusterDiagramDetail.ClusterDiagramId,
                        DetailId = clusterDiagramDetail.DetailId,
                        StartNumber = 0,
                        EndNumber = 0,
                        NormOutput = 0,
                        Output = 0,
                        StartOutput = 0,
                        Date = date,
                        DeviceIp = clusterDiagramDetail.DeviceCode
                    });
                }
            }

            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Ban hành thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình ban hành";
            return BadRequest(_responseDto);
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPost("re-promulgate")]
        public async Task<IActionResult> RePromulgate([FromBody] PromulgateDto promulgateDto)
        {
            var clusterDiagram = await _clusterDiagramService.Get(promulgateDto.ClusterDiagramId);
            var clusterDiagramDetails = await _clusterDiagramDetailService.GetByClusterDiagramId(promulgateDto.ClusterDiagramId);
            var date = promulgateDto.Date ?? DateTime.Now.Date;
            if (await _trackOutputService.CheckClusterDiagram(promulgateDto))
            {
                var trackOutputs = await _trackOutputService.GetAll(promulgateDto.ClusterDiagramId, date);
                _trackOutputService.DeleteRange(trackOutputs);
            }
            if (clusterDiagram == null || clusterDiagramDetails == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = clusterDiagram == null ? "Sơ đồ cụm ko tồn tại" : "Chưa có chi tiết nào trong sơ đồ cụm";
                return NotFound(_responseDto);
            }

            foreach (var clusterDiagramDetail in clusterDiagramDetails)
            {
                _trackOutputService.Add(new TrackOutput
                {
                    SerialNumber = clusterDiagramDetail.SerialNumber,
                    ClusterId = clusterDiagram.ClusterId,
                    ClusterDiagramId = clusterDiagramDetail.ClusterDiagramId,
                    DetailId = clusterDiagramDetail.DetailId,
                    StartNumber = 0,
                    EndNumber = 0,
                    NormOutput = 0,
                    Output = 0,
                    StartOutput = 0,
                    Date = date
                });
            }

            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = $"Ban hành lại ngày {date.Date.ToShortDateString()} thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình ban hành";
            return BadRequest(_responseDto);
        }

        //[Authorize(Roles = "ADMIN")]
        //[HttpPost("promulgate-all/{date}")]
        //public async Task<IActionResult> PromulgateAll(DateTime date)
        //{
        //    var clusterDiagrams = await _clusterDiagramService.GetAll();
        //    clusterDiagrams = clusterDiagrams.Where(x => x.IsChoose).ToList();

        //    foreach (var clusterDiagram in clusterDiagrams)
        //    {
        //        var clusterDiagramDetails = await _clusterDiagramDetailService.GetByClusterDiagramId(clusterDiagram.Id);
        //        if(await _trackOutputService.CheckClusterDiagram(new PromulgateDto
        //        {
        //            ClusterDiagramId = clusterDiagram.Id,
        //            Date = date,
        //        }))
        //        {
        //            continue;
        //        }
        //        foreach (var clusterDiagramDetail in clusterDiagramDetails)
        //        {
        //            _trackOutputService.Add(new TrackOutput
        //            {
        //                SerialNumber = clusterDiagramDetail.SerialNumber,
        //                ClusterId = clusterDiagram.ClusterId,
        //                ClusterDiagramId = clusterDiagramDetail.ClusterDiagramId,
        //                DetailId = clusterDiagramDetail.DetailId,
        //                StartNumber = 0,
        //                EndNumber = 0,
        //                NormOutput = 0,
        //                Output = 0,
        //                StartOutput = 0,
        //                Date = date,
        //                DeviceIp = clusterDiagramDetail.DeviceCode ?? "0.0.0.0"
        //            });
        //        }
        //    }

        //    if (await _userService.SaveAllChange())
        //    {
        //        _responseDto.Message = "Ban hành thành công";
        //        return Ok(_responseDto);
        //    }

        //    _responseDto.IsSuccess = false;
        //    _responseDto.Message = "Lỗi trong quá trình ban hành";
        //    return BadRequest(_responseDto);
        //}

        [Authorize(Roles = "ADMIN")]
        [HttpPost("promulgate-all/{date}")]
        public async Task<IActionResult> PromulgateAll2(DateTime date)
        {
            var result = await _cacheService.GetCacheAsync("CopyDate");
            if (result == null)
            {
                return NotFound();
            }
            var trackOutputs = JsonSerializer.Deserialize<List<TrackOutput>>(result.Value);

            foreach (var trackOutput in trackOutputs)
            {
                if (!await _trackOutputService.CheckDetailInCluster(trackOutput.ClusterId, trackOutput.DetailId, date))
                {
                    _trackOutputService.Add(new TrackOutput
                    {
                        SerialNumber = trackOutput.SerialNumber,
                        ClusterId = trackOutput.ClusterId,
                        ClusterDiagramId = trackOutput.ClusterDiagramId,
                        DetailId = trackOutput.DetailId,
                        StartNumber = 0,
                        EndNumber = 0,
                        NormOutput = 0,
                        Output = 0,
                        StartOutput = 0,
                        Date = date,
                        DeviceIp = trackOutput.DeviceIp ?? "0.0.0.0"

                    });
                }
            }

            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Ban hành thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình ban hành";
            return BadRequest(_responseDto);
        }


        //[Authorize(Roles = "ADMIN")]
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] TrackOutputDto trackOutputDto)
        {
            var cluster = await _clusterService.Get(trackOutputDto.ClusterId);
            var clusterDiagram = await _clusterDiagramService.Get(trackOutputDto.ClusterDiagramId);
            var detail = await _detailService.Get(trackOutputDto.DetailId);

            if (cluster == null || clusterDiagram == null || detail == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = cluster == null ? "Không tìm thấy cụm"
                    : clusterDiagram == null ? "Không thấy sơ đồ cụm"
                    : "Không thấy chi tiết";
                return NotFound(_responseDto);
            }

            var maxSerialNumber = await _trackOutputService.MaxSerialNumber(cluster.Id, trackOutputDto.Date);
            trackOutputDto.SerialNumber = maxSerialNumber + 1;

            _trackOutputService.Add(_mapper.Map<TrackOutput>(trackOutputDto));

            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Thêm thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình thêm";
            return BadRequest(_responseDto);
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] TrackOutputDto trackOutputDto)
        {
            var cluster = await _clusterService.Get(trackOutputDto.ClusterId);
            var detail = await _detailService.Get(trackOutputDto.DetailId);

            if (cluster == null || detail == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = cluster == null ? "Không tìm thấy cụm"
                    : "Không thấy chi tiết";
                return NotFound(_responseDto);
            }
            var trackOutput = await _trackOutputService.Get(trackOutputDto.Id);
            if (trackOutput == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }

            trackOutputDto.StartNumber = trackOutputDto.StartOutput + 1;
            trackOutputDto.EndNumber = trackOutputDto.StartOutput + trackOutputDto.NormOutput;
            if (trackOutputDto.DeviceIp == null)
            {
                trackOutputDto.DeviceIp = trackOutput.DeviceIp;
            }

            _mapper.Map(trackOutputDto, trackOutput);
            _trackOutputService.Update(trackOutput);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Cập nhật thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình cập nhật";
            return BadRequest(_responseDto);
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPut("move-up/{trackOutputId}")]
        public async Task<IActionResult> MoveUp(long trackOutputId)
        {
            var trackOutput = await _trackOutputService.Get(trackOutputId);

            if (trackOutput == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }

            if (trackOutput.SerialNumber == 1)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Không thể di chuyển lên được nữa";
                return BadRequest(_responseDto);
            }

            var serialNumber = trackOutput.SerialNumber;
            var serialNumberBefore = trackOutput.SerialNumber - 1;
            var trackOutputBefore = await _trackOutputService.GetBySerialNumber(trackOutput.ClusterId, serialNumberBefore, trackOutput.Date);

            trackOutput.SerialNumber = serialNumberBefore;
            trackOutputBefore.SerialNumber = serialNumber;

            _trackOutputService.Update(trackOutput);
            _trackOutputService.Update(trackOutputBefore);

            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Cập nhật thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình cập nhật";
            return BadRequest(_responseDto);
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPut("move-down/{trackOutputId}")]
        public async Task<IActionResult> MoveDown(long trackOutputId)
        {
            var trackOutput = await _trackOutputService.Get(trackOutputId);

            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Cập nhật thành công";
                return Ok(_responseDto);
            }

            if (await _trackOutputService.CheckMaxSerialNumber(trackOutput.ClusterId, trackOutput.SerialNumber, trackOutput.Date))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Không thể di chuyển xuống được nữa";
                return BadRequest(_responseDto);
            }
            var serialNumber = trackOutput.SerialNumber;
            var serialNumberAfter = trackOutput.SerialNumber + 1;
            var trackOutputAfter = await _trackOutputService.GetBySerialNumber(trackOutput.ClusterId, serialNumberAfter, trackOutput.Date);

            trackOutput.SerialNumber = serialNumberAfter;
            trackOutputAfter.SerialNumber = serialNumber;

            _trackOutputService.Update(trackOutput);
            _trackOutputService.Update(trackOutputAfter);

            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Cập nhật thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình cập nhật";
            return BadRequest(_responseDto);
        }
        [Authorize(Roles = "ADMIN")]
        [HttpPut("supplement-output/{trackOutputId}/{supplementOutput}")]
        public async Task<IActionResult> UpdateSupplementOutput(long trackOutputId, int supplementOutput)
        {
            var trackOutput = await _trackOutputService.Get(trackOutputId);
            if (trackOutput == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }

            trackOutput.SupplementOutput = supplementOutput;
            _trackOutputService.Update(trackOutput);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Cập nhật thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình cập nhật";
            return BadRequest(_responseDto);
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPut("update-serial-number/{clusterId}/{date}")]
        public async Task<IActionResult> UpdateSerialNumber(int clusterId, DateTime date)
        {
            var trackOutputs = await _trackOutputService.GetByClusterIdForDate(clusterId, date);
            if (trackOutputs == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }
            var clusterDiagramDetails = await _clusterDiagramDetailService.GetByClusterDiagramId(trackOutputs.FirstOrDefault()!.ClusterDiagramId??1);
            for (int i = 0; i < clusterDiagramDetails.Count; i++)
            {
                clusterDiagramDetails[i].SerialNumber = i + 1;
                _clusterDiagramDetailService.Update(clusterDiagramDetails[i]);
            }
            for (int i = 0; i < trackOutputs.Count; i++)
            {
                trackOutputs[i].SerialNumber = i + 1;
                _trackOutputService.Update(trackOutputs[i]);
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

        //[HttpPut("copy-date/{date}")]
        //public async Task<IActionResult> CopyDate(DateTime date, [FromQuery] int? lineId)
        //{
        //    var clusterDiagrams = await _clusterDiagramService.GetAll();
        //    var trackOutputs = await _trackOutputService.GetAll(date);

        //    if (lineId != null && lineId != 0)
        //    {
        //        trackOutputs = trackOutputs.Where(x => x.Cluster.LineId == lineId).ToList();
        //    }

        //    var clusterIds = trackOutputs.Select(x => x.ClusterId).Distinct().ToList();
        //    var clusterDiagramIds = trackOutputs.Select(x => x.ClusterDiagramId).Distinct().ToList();
        //    var clusterDiagramDetails = await _clusterDiagramDetailService.GetAll();
        //    _clusterDiagramDetailService.DeleteRange(clusterDiagramDetails);

        //    foreach (var clusterId in clusterIds)
        //    {
        //        var trackOutputsByDiagram = trackOutputs.Where(x => x.ClusterId == clusterId).ToList();
        //        var clusterDiagram = clusterDiagrams.FirstOrDefault(x => x.ClusterId == clusterId);
        //        if (clusterDiagram == null) continue;
        //        foreach (var trackOutput in trackOutputsByDiagram)
        //        {
        //            _clusterDiagramDetailService.Add(new ClusterDiagramDetail
        //            {
        //                SerialNumber = trackOutput.SerialNumber,
        //                ClusterDiagramId = clusterDiagram.Id,
        //                DetailId = trackOutput.DetailId,
        //                DeviceCode = trackOutput.DeviceIp,
        //                UserId = trackOutput.UserId,
        //                CountDown = trackOutput.CountDown,
        //            });
        //        }
        //    }

        //    if (await _userService.SaveAllChange())
        //    {
        //        _responseDto.Message = "Thành công";
        //        return Ok(_responseDto);
        //    }

        //    _responseDto.IsSuccess = false;
        //    _responseDto.Message = "Lỗi trong quá trình xử lý";
        //    return BadRequest(_responseDto);

        //}

        [HttpPut("copy-date/{date}")]
        public async Task<IActionResult> CopyDate2(DateTime date, [FromQuery] int? lineId)
        {
            //var clusterDiagrams = await _clusterDiagramService.GetAll();
            var trackOutputs = await _trackOutputService.GetAll(date);

            if (lineId != null && lineId != 0)
            {
                trackOutputs = trackOutputs.Where(x => x.Cluster.LineId == lineId).ToList();
            }
            var cache = await _cacheService.GetCacheAsync("CopyDate");
            if (cache != null)
            {
                _cacheService.Delete(cache);
            }
            var result = _mapper.Map<List<TrackOutputDto>>(trackOutputs);
            _cacheService.Add(new Cache { Key = "CopyDate", Value = JsonSerializer.Serialize(result), ExpirationTime = DateTime.Now.AddDays(30) });

            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình xử lý";
            return BadRequest(_responseDto);

        }

        [HttpPut("update-the-day-before-column/{date}")]
        public async Task<IActionResult> UpdateTheDayBeforeColumn(DateTime date)
        {
            var trackOutputs = await _trackOutputService.GetAll(date);
            var theDayBefore = await _trackOutputService.GetDayBefore(date);
            var theDateOnlyBefore = DateOnly.FromDateTime(theDayBefore);

            foreach (var trackOutput in trackOutputs)
            {
                var cluster = await _clusterService.Get(trackOutput.ClusterId);
                var timeColumns = await _timeColumnService.GetAll(cluster.LineId, theDateOnlyBefore);
                var trackOutputTheDayBefore = await _trackOutputService.Get(trackOutput.ClusterId, trackOutput.DetailId, theDayBefore);
                int totalOutput = 0;
                foreach (var column in timeColumns)
                {
                    var output = trackOutputTheDayBefore == null ? 0 : await _buttonPressHistoryService.SumOutputByTime(trackOutputTheDayBefore.Id, column.StartTime, column.EndTime, theDateOnlyBefore);
                    totalOutput += output;
                }
                var startOutput = trackOutputTheDayBefore == null ? 0 : trackOutputTheDayBefore.StartOutput + totalOutput;
                trackOutput.StartOutput = startOutput;
                trackOutput.Output = totalOutput;
                trackOutput.StartNumber = startOutput + 1;
                trackOutput.EndNumber = startOutput + trackOutput.NormOutput;

                _trackOutputService.Update(trackOutput);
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

        [Authorize(Roles = "ADMIN")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var trackOutput = await _trackOutputService.Get(id);
            if (trackOutput == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Not found";
                return NotFound(_responseDto);
            }

            _trackOutputService.Delete(trackOutput);
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Xóa thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình xóa";
            return BadRequest(_responseDto);
        }

        [Authorize(Roles = "ADMIN")]
        [HttpDelete("{lineId}/{startDate}/{endDate}")]
        public async Task<IActionResult> Delete(int lineId, DateTime startDate, DateTime endDate)
        {
            var trackOutputs = await _trackOutputService.GetByLineId(lineId, startDate, endDate);
            foreach (var item in trackOutputs)
            {
                var trackOutput = await _trackOutputService.Get(item.Id);
                if (trackOutput == null)
                {
                    _responseDto.IsSuccess = false;
                    _responseDto.Message = "Not found";
                    return NotFound(_responseDto);
                }
                _trackOutputService.Delete(trackOutput);
            }
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Xóa thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình xóa";
            return BadRequest(_responseDto);
        }

        [Authorize(Roles = "ADMIN")]
        [HttpDelete("cluster/{clusterId}/{date}")]
        public async Task<IActionResult> Delete(int clusterId, DateTime date)
        {
            var trackOutputs = await _trackOutputService.GetByClusterIdForDate(clusterId, date);
            foreach (var item in trackOutputs)
            {
                _trackOutputService.Delete(item);
            }
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Xóa thành công";
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình xóa";
            return BadRequest(_responseDto);
        }

        //[Authorize(Roles = "ADMIN")]
        [HttpDelete("date/{date}")]
        public async Task<IActionResult> Delete(DateTime date)
        {
            if (date < DateTime.Now.Date.AddDays(1))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Nguy hiểm!!!!";
                return BadRequest(_responseDto);
            }

            var trackOutputs = await _trackOutputService.GetChartLine(date);
            foreach (var item in trackOutputs)
            {
                var trackOutput = await _trackOutputService.Get(item.Id);
                if (trackOutput == null)
                {
                    _responseDto.IsSuccess = false;
                    _responseDto.Message = "Not found";
                    return NotFound(_responseDto);
                }
                _trackOutputService.Delete(trackOutput);
            }
            if (await _userService.SaveAllChange())
            {
                _responseDto.Message = "Xóa thành công";
                return Ok(_responseDto);
            }

            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình xóa";
            return BadRequest(_responseDto);
        }

        private async Task<List<Dashboard2Dto>> Dashboard2AllByDate(DateTime date)
        {
            var timeColumns = await _timeColumnService.GetAll(DateOnly.FromDateTime(date));
            var lineIds = await _userLineService.GetLineIdsByUser(User.GetUserId());
            var dashboard2s = new List<Dashboard2Dto>();
            var targets = new List<TargetDto>();

            foreach (var lineId in lineIds)
            {
                var actuals = new List<int>();
                var line = await _lineService.Get(lineId);
                var lastClusterId = await _trackOutputService.GetLastCluster(lineId, date);
                var cluster = await _clusterService.Get(lastClusterId);
                var lastDetail = await _trackOutputService.GetLastDetail(lastClusterId, date);
                if (lastDetail.Detail == null) continue;
                var worker = await _workerService.GetAsync(lastDetail.WorkerId ?? 0);
                foreach (var column in timeColumns)
                {
                    var actual = await _buttonPressHistoryService.SumOutputByTime(lastDetail.Id, column.StartTime, column.EndTime, DateOnly.FromDateTime(lastDetail.Date.Date));
                    var seconds = (int)Math.Ceiling(_timeColumnService.SecondsPerProduct(column.StartTime, column.EndTime, actual));

                    dashboard2s.Add(new Dashboard2Dto
                    {
                        Id = lastDetail.Id + $"{column.Id}",
                        LineCode = line.SerialNumber,
                        LineName = line.Name,
                        ClusterCode = cluster.ClusterCode,
                        ClusterName = cluster.Name,
                        TrackOutputId = lastDetail.Id,
                        OrderCode = "",
                        TimeFrame = column.StartTime.ToShortTimeString() + " - " + column.EndTime.ToShortTimeString(),
                        WorkerId = worker != null ? worker.Id : null,
                        WorkerCode = worker != null ? worker.Code : null,
                        WorkerName = worker != null ? worker.FullName : null,
                        DetailName = lastDetail.Detail.Name,
                        Target = lastDetail.NormOutput,
                        NumberOperation = lastDetail.SerialNumber,
                        Actual = actual,
                        TargetSAM = 0,
                        ActualSAM = seconds,
                        Date = lastDetail.Date,
                    });
                    actuals.Add(actual);
                }
            }

            return dashboard2s;
        }

        private async Task<List<Dashboard2Dto>> Dashboard2ByDate(DateTime date, int lineId)
        {
            var result = await _trackOutputService.GetChartCluster(lineId, date);
            var timeColumns = await _timeColumnService.GetAll(lineId, DateOnly.FromDateTime(date));
            var dashboard2s = new List<Dashboard2Dto>();
            var targets = new List<TargetDto>();
            var line = await _lineService.Get(lineId);
            double totalSeconds = await _timeColumnService.TotalSeconds(lineId, date);
            foreach (var item in result)
            {
                var actuals = new List<int>();
                var cluster = await _clusterService.Get(item.ClusterId);
                foreach (var column in timeColumns)
                {
                    var worker = await _workerService.GetAsync(item.WorkerId ?? 0);
                    var actual = await _buttonPressHistoryService.SumOutputByTime(item.Id, column.StartTime, column.EndTime, DateOnly.FromDateTime(item.Date.Date));
                    var seconds = (int)Math.Ceiling(_timeColumnService.SecondsPerProduct(column.StartTime, column.EndTime, actual));

                    dashboard2s.Add(new Dashboard2Dto
                    {
                        Id = item.Id + $"{column.Id}",
                        LineCode = line.SerialNumber,
                        LineName = line.Name,
                        ClusterCode = cluster.ClusterCode,
                        ClusterName = cluster.Name,
                        TrackOutputId = item.Id,
                        OrderCode = "",
                        TimeFrame = column.StartTime.ToShortTimeString() + " - " + column.EndTime.ToShortTimeString(),
                        WorkerId = worker != null ? worker.Id : (int?)null,
                        WorkerCode = worker != null ? worker.Code : null,
                        WorkerName = worker != null ? worker.FullName : null,
                        DetailName = item.Detail.Name,
                        Target = item.NormOutput,
                        NumberOperation = item.SerialNumber,
                        Actual = actual,
                        TargetSAM = item.NormOutput == 0 ? 0 : (int)Math.Ceiling(totalSeconds / item.NormOutput),
                        ActualSAM = seconds,
                        Date = item.Date,
                    });
                    actuals.Add(actual);
                }
            }

            return dashboard2s;
        }

        private List<DateTime> GetDatesInRange(DateTime start, DateTime end)
        {
            var dates = new List<DateTime>();
            for (DateTime date = start; date <= end; date = date.AddDays(1))
            {
                dates.Add(date);
            }
            return dates;
        }

        [HttpDelete("remove-duplicates")]
        public async Task<IActionResult> RemoveDuplicates()
        {
            var date = DateTime.Now.Date;
            var result = await _trackOutputService.GetAll(date);
            result = result.Where(x => x.DeviceIp.Count() > 1).ToList();
            if (result.Count > 0)
            {
                _responseDto.Result = (_mapper.Map<List<TrackOutputResultDto>>(result)).OrderBy(x=>x.DeviceIp);
                return Ok(_responseDto);
            }
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Lỗi trong quá trình xóa";
            return BadRequest(_responseDto);
        }
    }
}
