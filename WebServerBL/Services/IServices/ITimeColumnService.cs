using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Helpers;

namespace WebServerBL.Services.IServices
{
    public interface ITimeColumnService
    {
        Task<PagedList<TimeColumnDisplayDto>> GetAll(TimeColumnParams timeColumnParams);
        Task<List<TimeColumn>> GetAll(int lineId);
        Task<List<TimeColumn>> GetAll(DateOnly date);
        Task<List<TimeColumn>> GetAll(int lineId, DateOnly date);
        Task<List<TimeColumn>> GetAll(string nameColumn, DateOnly date);
        Task<List<TimeColumn>> GetAll(int lineId, int week, int year);
        Task<TimeColumn> Get(long id);
        Task<TimeColumn> Get(string nameColumn, int lineId, DateOnly date);
        void Add(TimeColumn timeColumn);
        void Update(TimeColumn timeColumn);
        void Delete(TimeColumn timeColumn);
        bool IsDateTimeInRange(DateOnly date, TimeOnly startTime, TimeOnly endTime);
        //bool IsValidForDay(TimeColumn timeColumn, DateTime date);
        Task<bool> CheckNameClolumn(int lineId, string nameColumn);
        Task<bool> IsDateInRange(string nameColumn, int lineId, DateOnly date);
        Task<double> TargetBySeconds(int lineId, int target, int timeOff, TimeOnly startTime, TimeOnly endTime, DateOnly date, TimeColumn timeColumn);
        Task<double> TargetActualBySeconds(int lineId, int target, DateOnly date);
        Task<int> TotalSecondsUntilNow(int lineId, DateOnly date);
        double SecondsPerProduct(TimeOnly startTime, TimeOnly endTime, int quantity);
        Task<DateTime> SetDateTimeNow();
        Task<long> TotalSeconds(int lineId, DateTime date);
    }
}
