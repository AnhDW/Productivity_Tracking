using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Helpers;

namespace WebServerBL.Services.IServices
{
    public interface ILightsSignalsHistoryService
    {
        Task<List<LightsSignalsHistoryDto>> GetAll();
        Task<LightsSignalsHistory> Get(long id);
        Task<LightsSignalsHistory> GetLastLightsSignalsHistory(string deviceIp, int lightSignalId);
        void Add(LightsSignalsHistory history);
        void Update(LightsSignalsHistory history);
        void Delete(LightsSignalsHistory history);
    }
}
