using Microsoft.AspNetCore.SignalR;
using WebServerBL.Dtos;
using WebServerBL.HubServices.IHubServices;
using WebServerBL.Services.IServices;
using WebServerBL.SignalR;

namespace WebServerBL.HubServices
{
    public class NotificationHubService : INotificationHubService
    {
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly ILightBoxService _lightBoxService;
        private readonly ILightSignalService _lightSignalService;
        private readonly IRecordLightSignalService _recordLightSignalService;
        private readonly ILineService _lineService;
        private readonly IClusterService _clusterService;
        protected ResponseDto _responseDto;

        public NotificationHubService(IHubContext<NotificationHub> hubContext, ILightBoxService lightBoxService, ILightSignalService lightSignalService, IRecordLightSignalService recordLightSignalService, ILineService lineService, IClusterService clusterService)
        {
            _hubContext = hubContext;
            _lightBoxService = lightBoxService;
            _lightSignalService = lightSignalService;
            _recordLightSignalService = recordLightSignalService;
            _lineService = lineService;
            _clusterService = clusterService;
            _responseDto = new ResponseDto();
        }

        public async Task GetAllLight()
        {
            var lightBoxes = await _lightBoxService.GetAllDisplay();
            var lightBoxTasks = new List<Task>();

            foreach (var lightBox in lightBoxes)
            {
                lightBoxTasks.Add(Task.Run(async () =>
                {
                    var recordLightSignalDisplay = new List<RecordLightSignalDisplayDto>();
                    var recordLightSignals = await _recordLightSignalService.GetAll(lightBox.IpDevice);
                    var cluster = await _clusterService.GetByLightBoxAsync(lightBox.IpDevice);
                    if (cluster != null)
                    {

                        var line = await _lineService.Get(cluster.LineId);
                        var recordLightSignalTasks = new List<Task>();
                        foreach (var recordLightSignal in recordLightSignals)
                        {
                            recordLightSignalTasks.Add(Task.Run(async () =>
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
                            }));
                        }
                        await Task.WhenAll(recordLightSignalTasks);
                        lightBox.LineSerialNumber = line.SerialNumber;
                        lightBox.ClusterSerialNumber = cluster.SerialNumber;
                        lightBox.LineName = line.Name;
                        lightBox.ClusterName = cluster.Name;
                        lightBox.RecordLightSignalDisplay = recordLightSignalDisplay.OrderBy(x => x.LightSignalId).ToList();
                    }
                }));
            }
            await Task.WhenAll(lightBoxTasks);

            _responseDto.Result = lightBoxes.OrderBy(x => x.LineSerialNumber).ThenBy(x => x.ClusterSerialNumber);

            await _hubContext.Clients.All.SendAsync("AllLight", _responseDto);
        }

        public async Task SendNotification(string message)
        {
            await _hubContext.Clients.All.SendAsync("ReceiveNotification", "Thông báo:" + message);
        }
    }
}
