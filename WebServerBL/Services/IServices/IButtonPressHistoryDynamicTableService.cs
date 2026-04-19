using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Helpers;

namespace WebServerBL.Services.IServices
{
    public interface IButtonPressHistoryDynamicTableService
    {
        Task CreateTableIfNotExistsAsync(string tableName);
        Task<PagedList<ButtonPressHistoryDto>> GetAll(string tableName);
        Task<List<ButtonPressHistory>> GetButtonPressHistories(string tableName);
        Task<ButtonPressHistory> Get(string tableName);
        Task<int> SumOutputByTimeFromDynamicTable(string tableName, long trackOutputId, TimeOnly startTime, TimeOnly endTime, DateOnly date);
        void Add(ButtonPressHistory buttonPressHistory);
        void Update(ButtonPressHistory buttonPressHistory);
        void Delete(ButtonPressHistory buttonPressHistory);
        string CreateTableName(DateTime date);
    }
}
