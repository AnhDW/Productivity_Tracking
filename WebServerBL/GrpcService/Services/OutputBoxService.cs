using Grpc.Core;
using WebServerBL.GrpcService.Protos;
using WebServerBL.Services.IServices;

namespace WebServerBL.GrpcService.Services
{
    public class OutputBoxService : OutputBox.OutputBoxBase
    {
        private readonly IOutputBoxService _outputBoxService;
        private readonly ITrackOutputService _trackOutputService;
        private readonly ITimeColumnService _timeColumnService;
        private readonly IButtonPressHistoryService _buttonPressHistoryService;

        public OutputBoxService(IOutputBoxService outputBoxService, ITrackOutputService trackOutputService, ITimeColumnService timeColumnService, IButtonPressHistoryService buttonPressHistoryService)
        {
            _outputBoxService = outputBoxService;
            _trackOutputService = trackOutputService;
            _timeColumnService = timeColumnService;
            _buttonPressHistoryService = buttonPressHistoryService;
        }

        public override async Task<OutputDeviceResponse> GetOutputDevice(OutputDeviceRequest request, ServerCallContext context)
        {
            var box = await _outputBoxService.Get(request.Ip);
            var trackOutput = await _trackOutputService.Get(request.Ip);

            if (box == null || trackOutput == null)
            {
                return new OutputDeviceResponse
                {
                    IsSuccess = false,
                    Result = box == null ? 6666 : 7777,
                    Message = box == null ? "Không tìm thấy thiết bị" : "Chi tiết chưa được ban hành"
                };
            }

            var timeColumns = await _timeColumnService.GetAll(trackOutput.Cluster.LineId, DateOnly.FromDateTime(DateTime.Now));

            List<int> timeColumnOutputs = new();
            foreach (var column in timeColumns)
            {
                var actualOutputByTime = await _buttonPressHistoryService.SumOutputByTime(trackOutput.Id, column.StartTime, column.EndTime, DateOnly.FromDateTime(trackOutput.Date.Date));
                timeColumnOutputs.Add(actualOutputByTime);
            }

            int output = timeColumnOutputs.Sum(x => x);

            return new OutputDeviceResponse
            {
                IsSuccess = true,
                Result = output,
                Message = "Thành công"
            };
        }
    }
}
