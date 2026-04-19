using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Helpers;

namespace WebServerBL.Services.IServices
{
    public interface ITrackOutputService
    {
        Task<PagedList<TrackOutputResultDto>> GetAll(TrackOutputParams trackOutputParams);
        Task<List<TrackOutput>> GetAll(DateTime date);
        Task<List<TrackOutput>> GetAll(long clusterDiagramId, DateTime date);
        Task<List<TrackOutput>> GetByClusterIdForDate(long clusterId, DateTime date);
        Task<List<TrackOutput>> GetByClusterIdsForDate(List<int> clusterIds, DateTime date);
        Task<List<TrackOutputResultDto>> GetChartLineByMonth(int lineId, int month, int year);
        Task<List<TrackOutputResultDto>> GetChartByMonth(int month, int year);
        Task<List<TrackOutputResultDto>> GetChartLine(DateTime date);
        Task<List<TrackOutputResultDto>> GetChartCluster(int lineId, DateTime date);
        Task<List<TrackOutputResultDto>> GetByLineId(int lineId, DateTime startDate, DateTime endDate);
        Task<List<TrackOutputResultDto>> GetChartDetail(int clusterId, DateTime date);
        Task<int> GetLastCluster(int lineId, DateTime date);
        Task<int> MaxSerialNumber(int clusterId, DateTime date);
        Task<TrackOutputResultDto> GetLastDetail(int clusterId, DateTime date);
        Task<List<TrackOutputResultDto>> GetLastDetailsByLines(List<int> lineIds, DateTime date);
        Task<TrackOutput> Get(long id);
        Task<TrackOutput> GetTheDayBefore(long id, DateTime dateTime);
        Task<TrackOutput> Get(string ip);
        Task<TrackOutput> Get(int clusterId, int detailId, DateTime date);
        Task<TrackOutput> GetBySerialNumber(int clusterId, int serialNumber, DateTime date);
        Task<TrackOutput> GetByLine(int lineId, int detailId, DateTime date);
        void Add(TrackOutput trackOutput);
        void Update(TrackOutput trackOutput);
        void Delete(TrackOutput trackOutput);
        void AddRange(List<TrackOutput> trackOutputs);
        void UpdateRange(List<TrackOutput> trackOutputs);
        void DeleteRange(List<TrackOutput> trackOutputs);
        Task<bool> CheckClusterDiagram(PromulgateDto promulgateDto);
        Task<bool> CheckDetail(int clusterId, int detailId, DateTime date);
        Task<bool> CheckLastDetail(int clusterId, DateTime date);
        Task<bool> CheckMaxSerialNumber(int clusterId, int serialNumber , DateTime date);
        Task<bool> CheckClusterExists(int clusterId, DateTime date);
        Task<bool> CheckDetailInCluster(int clusterId, int detailId, DateTime date);
        Task<DateTime> GetDayBefore(DateTime date);
    }
}
