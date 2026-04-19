using WebServerBL.Dtos;
using WebServerBL.Entities;

namespace WebServerBL.Services.IServices
{
    public interface IRecordLightSignalService
    {
        Task<List<RecordLightSignal>> GetAll();
        Task<List<RecordLightSignalDto>> GetAll(string deviceIp);
        Task<List<RecordLightSignal>> GetByDeviceIp(string deviceIp);
        Task<List<RecordLightSignal>> GetLedOn();
        Task<List<RecordLightSignal>> GetLedOnNotSound();
        Task<List<RecordLightSignal>> GetByColor(int lightSignalId);
        Task<RecordLightSignal> Get(string deviceIp, int lightSignalId);
        Task<bool> Check(string deviceIp, int lightSignalId);
        Task<bool> CheckLedOn();
        Task<bool> CheckLedOn(string deviceIp, int lightSignalId);
        Task<bool> CheckLedOffByColor(int lightSignalId);
        Task<bool> CheckActiveByDevice(string deviceIp);
        void Add(RecordLightSignal recordLightSignal);
        void Update(RecordLightSignal recordLightSignal);
        void Delete(RecordLightSignal recordLightSignal);
    }
}
