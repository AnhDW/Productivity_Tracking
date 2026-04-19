using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Helpers;

namespace WebServerBL.Services.IServices
{
    public interface IButtonPressHistoryService
    {
        Task CreateTableIfNotExistsAsync(string tableName);
        Task<bool> TableExistsAsync(string tableName);
        Task<PagedList<ButtonPressHistoryDto>> GetAll(ButtonPressHistoryParams buttonPressHistoryParams);
        Task<List<ButtonPressHistory>> GetAllByTimeColumn(long trackOutputId, DateTime start, DateTime end);
        Task<ButtonPressHistory> Get(long id);
        Task<int> SumOutputByTime(long trackOutputId, TimeOnly startTime, TimeOnly endTime, DateOnly date);
        Task<int> SumOutputByDate(long trackOutputId);
        void Add(ButtonPressHistory buttonPressHistory);
        void Update(ButtonPressHistory buttonPressHistory);
        void Delete(ButtonPressHistory buttonPressHistory);
        void MapTableName(string tableName);
        Task<List<ButtonPressHistoryDto>> GetButtonPressHistories(string tableName);
        string CreateTableName(DateTime date);
        Task<List<TimeDifferencesDto>> GetTimeDifferences(long trackOutputId, DateTime startTime, DateTime endTime);
    }
}
