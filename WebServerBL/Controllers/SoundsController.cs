using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using NAudio.Wave;
using System.Media;
using WebServerBL.Services.IServices;

namespace WebServerBL.Controllers
{
    [EnableRateLimiting("api")]
    [Route("api/[controller]")]
    [ApiController]
    public class SoundsController : ControllerBase
    {
        private readonly ISoundService _soundService;
        private readonly IClusterService _clusterService;
        private readonly ILineService _lineService;
        private readonly ILightSignalService _lightSignalService;
        private readonly IRecordLightSignalService _recordLightSignalService;

        public SoundsController(ISoundService soundService, IRecordLightSignalService recordLightSignalService, IClusterService clusterService, ILineService lineService, ILightSignalService lightSignalService)
        {
            _soundService = soundService;
            _recordLightSignalService = recordLightSignalService;
            _clusterService = clusterService;
            _lineService = lineService;
            _lightSignalService = lightSignalService;
        }

        //[HttpGet("play-sound-until-off")]
        //public async Task<IActionResult> PlaySoundUntilOff()
        //{

        //    await Task.Run(async () =>
        //    {
        //        while (true)
        //        {

        //            if (await _recordLightSignalService.CheckLedOn())
        //            {
        //                var recordLightSignals = await _recordLightSignalService.GetLedOn();
        //                foreach (var recordLightSignal in recordLightSignals)
        //                {
        //                    var cluster = await _clusterService.GetByLightBox(recordLightSignal.DeviceIp);
        //                    var line = await _lineService.Get(cluster.LineId);
        //                    var lightSignal = await _lightSignalService.Get(recordLightSignal.LightSignalId);
        //                    _soundService.Start();
        //                    _soundService.LineNumber(line.SerialNumber);
        //                    _soundService.ClusterNumber(cluster.SerialNumber);
        //                    _soundService.LightSignal(lightSignal.ColorName.ToLowerInvariant());

        //                    await Task.Delay(1000);
        //                }
        //            }

        //        }
        //    });

        //    return Ok("Started playing sound until signal is off.");
        //}

    }
}
