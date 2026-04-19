using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Dynamic;
using WebServerBL.Dtos;
using WebServerBL.Helpers;
using WebServerBL.Services.IServices;

namespace WebServerBL.Controllers
{
    [EnableRateLimiting("api")]
    [Route("api/[controller]")]
    [ApiController]
    public class TrackOutputsNoTokenController : ControllerBase
    {
        private readonly ITrackOutputService _trackOutputService;
        private readonly IClusterDiagramDetailService _clusterDiagramDetailService;
        private readonly IClusterDiagramService _clusterDiagramService;
        private readonly IClusterService _clusterService;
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
        protected ResponseDto _responseDto;

        public TrackOutputsNoTokenController(ITrackOutputService trackOutputService, IClusterDiagramDetailService clusterDiagramDetailService, IClusterDiagramService clusterDiagramService, IClusterService clusterService, ILineService lineService, IDetailService detailService, IUserService userService, IUserLineService userLineService, ITimeColumnService timeColumnService, IButtonPressHistoryService buttonPressHistoryService, IColorOfProportionService colorOfProportionService, IOutputBoxService outputBoxService, IProductionPlanService productionPlanService, IMapper mapper, IWorkerService workerService)
        {
            _trackOutputService = trackOutputService;
            _clusterDiagramDetailService = clusterDiagramDetailService;
            _clusterDiagramService = clusterDiagramService;
            _clusterService = clusterService;
            _lineService = lineService;
            _detailService = detailService;
            _userService = userService;
            _userLineService = userLineService;
            _timeColumnService = timeColumnService;
            _buttonPressHistoryService = buttonPressHistoryService;
            _colorOfProportionService = colorOfProportionService;
            _outputBoxService = outputBoxService;
            _productionPlanService = productionPlanService;
            _mapper = mapper;
            _workerService = workerService;
            _responseDto = new ResponseDto();
        }

        [HttpGet("output-chart/{date}")]
        public async Task<IActionResult> OutputChart([FromQuery] GlobalParams globalParams, DateTime date)
        {
            var result = await _trackOutputService.GetChartLine(date);
            var lineIds = result.Select(x => x.Cluster.LineId).Distinct().ToList();
            var timeColumns = await _timeColumnService.GetAll(DateOnly.FromDateTime(date));
            var trackOutputs = new List<ExpandoObject>();
            var colorOfProportions = await _colorOfProportionService.GetAll();
            var legends = colorOfProportions.Select(c => new {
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

        [HttpGet("output-detail-in-line-chart/{lineCode}/{date}")]
        public async Task<IActionResult> OutputDetailInLineChart([FromQuery] GlobalParams globalParams, int lineCode, DateTime date)
        {
            var line = await _lineService.GetByLineCode(lineCode);
            var lineId = line.Id;
            var result = await _trackOutputService.GetChartCluster(lineId, date);
            var timeColumns = await _timeColumnService.GetAll(lineId, DateOnly.FromDateTime(date));
            var trackOutputs = new List<ExpandoObject>();
            var colorOfProportions = await _colorOfProportionService.GetAll();
            var legends = colorOfProportions.Select(c => new {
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
                tasks.Add(Task.Run(async () => {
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

        [HttpGet("output-table/{date}")]
        public async Task<IActionResult> OutputTable([FromQuery] GlobalParams globalParams, DateTime date)
        {
            var result = await _trackOutputService.GetChartLine(date);
            var lineIdsByResult = result.Select(x => x.Cluster.LineId).ToList();
            var lineIds = result.Select(x => x.Cluster.LineId).Distinct().ToList();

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
                    if (globalParams.Language == "en" && line.EnglishName != null)
                    {
                        lineName = line.EnglishName;
                    }
                    dynamic trackOutput = new ExpandoObject();
                    trackOutput.Id = lastDetail.Id;
                    trackOutput.Label = lineName;
                    trackOutput.UserId = user != null ? user.Id : null;
                    trackOutput.FullName = user != null ? user.FullName : null;
                    trackOutput.UserCode = user != null ? user.UserCode : null;
                    trackOutput.WorkerId = worker != null ? worker.Id : (int?)null;
                    trackOutput.WorkerName = worker != null ? worker.FullName : null;
                    trackOutput.WorkerCode = worker != null ? worker.Code : null;
                    trackOutput.LineCode = line.SerialNumber;
                    trackOutput.Output = lastDetail.Output;
                    trackOutput.StartOutput = lastDetail.StartOutput;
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
        
        [HttpGet("output-detail-in-line-table/{lineCode}/{date}")]
        public async Task<IActionResult> OutputDetailInLineTable([FromQuery] GlobalParams globalParams, int lineCode, DateTime date)
        {
            var line = await _lineService.GetByLineCode(lineCode);
            var lineId = line.Id;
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

        [HttpGet("all-line-chart-by-month/{month}/{year}")]
        public async Task<IActionResult> AllLineChart([FromQuery] GlobalParams globalParams, int month, int year)
        {
            var lines = await _lineService.GetLines();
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

        [HttpGet("line-chart-by-month/{lineCode}/{month}/{year}")]
        public async Task<IActionResult> LineChartByMonth(int lineCode, int month, int year)
        {
            var line = await _lineService.GetByLineCode(lineCode);
            var lineId = line.Id;
            var result = await _trackOutputService.GetChartLineByMonth(lineId, month, year);
            var days = result.OrderBy(x => x.Date).Select(x => x.Date).Distinct().ToList();
            var timeColumns = await _timeColumnService.GetAll(lineId, DateOnly.FromDateTime(days.FirstOrDefault()));
            var trackOutputs = new List<ExpandoObject>();
            List<Task> tasks = new List<Task>();
            foreach (var day in days)
            {
                tasks.Add(Task.Run(async () =>
                {
                    var lastClusterId = await _trackOutputService.GetLastCluster(lineId, day);
                    var lastDetail = await _trackOutputService.GetLastDetail(lastClusterId, day);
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
                    trackOutput.Rate = lastDetail.NormOutput != 0 ? (int)(actualOutput / lastDetail.NormOutput * 100) : 0;
                    trackOutput.RateLabel = lastDetail.NormOutput != 0 ? $"{actualOutput / lastDetail.NormOutput * 100:F2}%" : "Chưa có mục tiêu";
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
                        trackOutput.Rate = lastDetail.NormOutput != 0 ? (int)(actualOutput / lastDetail.NormOutput * 100) : 0;
                        trackOutput.RateLabel = lastDetail.NormOutput != 0 ? $"{actualOutput / lastDetail.NormOutput * 100:F2}%" : "Chưa có mục tiêu";
                        trackOutputs.Add(trackOutput);
                    }
                    else
                    {
                        dynamic trackOutput = new ExpandoObject();
                        trackOutput.Label = $"{day.Day}/{day.Month}";
                        trackOutput.SerialNumber = day;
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

        [HttpGet("detail-all-line-chart/{date}")]
        public async Task<IActionResult> DetailAllLineChart([FromQuery] GlobalParams globalParams, DateTime date)
        {
            var result = await _trackOutputService.GetChartLine(date);
            var timeColumns = await _timeColumnService.GetAll(DateOnly.FromDateTime(date));
            var trackOutputs = new List<ExpandoObject>();
            var lineIds = result.Select(x => x.Cluster.LineId).Distinct().ToList();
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
                    trackOutput.target = target;
                    trackOutput.targetSeconds = tagetSeconds;

                    if (target > yAxisMax)
                    {
                        yAxisMax = target;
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

        [HttpGet("detai-in-line-chart/{lineCode}/{date}")]
        public async Task<IActionResult> DetailInLineChart([FromQuery] GlobalParams globalParams, int lineCode, DateTime date)
        {
            var line = await _lineService.GetByLineCode(lineCode);
            var lineId = line.Id;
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
                        var agvByTimeColumn = timeDifferencesByTimeColumn.Average(x => x.TimeDifferenceInSeconds) ?? 0;
                        timeColumnSeconds.Add((int)Math.Ceiling(agvByTimeColumn));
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
            List<int> timeColumnOutputs = new List<int>();
            var target = new List<int>();
            List<int> targetOutputs = new List<int>();
            foreach (var column in timeColumns)
            {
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
            }
            ((IDictionary<string, object>)trackOutput).Add("TimeColumnOutputs", timeColumnOutputs);
            trackOutputs.Add(trackOutput);
            _responseDto.Result = new { timeColumns = timeColumns.Select(x => x.NameColumn), target, trackOutputs };
            return Ok(_responseDto);
        }
        
        [HttpGet("detail-in-line-for-day/{lineCode}/{date}")]
        public async Task<IActionResult> DetailInLine([FromQuery] GlobalParams globalParams, int lineCode, DateTime date)
        {
            var line = await _lineService.GetByLineCode(lineCode);
            var lineId = line.Id;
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
    }
}
