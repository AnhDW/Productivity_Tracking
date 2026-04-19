using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WebServerBL.Dtos;
using WebServerBL.Helpers;
using WebServerBL.Services.IServices;

namespace WebServerBL.Controllers
{
    [EnableRateLimiting("api")]
    [Route("api/[controller]")]
    [ApiController]
    public class LightsSignalsHistoriesController : ControllerBase
    {
        private readonly ILightsSignalsHistoryService _lightsSignalsHistoryService;
        private readonly ILightSignalService _lightSignalService;
        private readonly ILightBoxService _lightBoxService;
        private readonly ILineService _lineService;
        private readonly IClusterService _clusterService;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        protected ResponseDto _responseDto;
        public LightsSignalsHistoriesController(ILightsSignalsHistoryService lightsSignalsHistoryService, ILineService lineService, IClusterService clusterService, IUserService userService, IMapper mapper, ILightSignalService lightSignalService, ILightBoxService lightBoxService)
        {
            _lightsSignalsHistoryService = lightsSignalsHistoryService;
            _lineService = lineService;
            _clusterService = clusterService;
            _userService = userService;
            _mapper = mapper;
            _responseDto = new ResponseDto();
            _lightSignalService = lightSignalService;
            _lightBoxService = lightBoxService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] LightsSignalsHistoryParams lightsSignalsHistoryParams)
        {
            var result = await _lightsSignalsHistoryService.GetAll();
            List<Task> tasks = new();
            List<LightsSignalsHistoryDisplayDto> resultDisplay = new();
            foreach (var item in result)
            {
                tasks.Add(Task.Run(async () =>
                {
                    var cluster = await _clusterService.GetByLightBoxAsync(item.DeviceIp);
                    var line = await _lineService.Get(cluster.LineId);
                    var lightSignal = await _lightSignalService.GetAsync(item.LightSignalId);
                    resultDisplay.Add(new LightsSignalsHistoryDisplayDto
                    {
                        LineId = line.Id,
                        ClusterId = cluster.Id,
                        LineName = line.Name,
                        ClusterName = cluster.Name,
                        ActionName = lightSignal.ActionName,
                        CreateTime = item.CreateTime,
                        LastTime = item.LastTime
                    });
                }));
            }

            await Task.WhenAll(tasks);

            resultDisplay = resultDisplay.OrderBy(x => x.CreateTime).ToList();
            if (lightsSignalsHistoryParams.LineId != null)
            {
                resultDisplay = resultDisplay.Where(x => x.LineId == lightsSignalsHistoryParams.LineId).ToList();
            }
            if(lightsSignalsHistoryParams.ClusterId != null)
            {
                resultDisplay = resultDisplay.Where(x => x.ClusterId == lightsSignalsHistoryParams.ClusterId).ToList();
            }
            if (lightsSignalsHistoryParams.Date != null)
            {
                resultDisplay = resultDisplay
                    .Where(x => x.CreateTime.Date == lightsSignalsHistoryParams.Date.Value.Date || 
                    x.LastTime.Date == lightsSignalsHistoryParams.Date.Value.Date).ToList();
            }

            _responseDto.Result = resultDisplay;
            return Ok(_responseDto);
        }
    }
}
