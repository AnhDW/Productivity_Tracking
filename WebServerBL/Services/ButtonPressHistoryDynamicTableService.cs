using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WebServerBL.Data;
using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Helpers;
using WebServerBL.Services.IServices;

namespace WebServerBL.Services
{
    public class ButtonPressHistoryDynamicTableService : IButtonPressHistoryDynamicTableService
    {
        private readonly AppDbContext _context;
        private readonly DbContextOptions<AppDbContext> _options;
        private readonly IMapper _mapper;

        public ButtonPressHistoryDynamicTableService(AppDbContext context, IMapper mapper, DbContextOptions<AppDbContext> options)
        {
            _context = context;
            _mapper = mapper;
            _options = options;
        }

        public void Add(ButtonPressHistory buttonPressHistory)
        {
            throw new NotImplementedException();
        }

        public Task CreateTableIfNotExistsAsync(string tableName)
        {
            throw new NotImplementedException();
        }

        public string CreateTableName(DateTime date)
        {
            throw new NotImplementedException();
        }

        public void Delete(ButtonPressHistory buttonPressHistory)
        {
            throw new NotImplementedException();
        }

        public Task<ButtonPressHistory> Get()
        {
            throw new NotImplementedException();
        }

        public Task<ButtonPressHistory> Get(string tableName)
        {
            throw new NotImplementedException();
        }

        public Task<PagedList<ButtonPressHistoryDto>> GetAll()
        {
            throw new NotImplementedException();
        }

        public Task<PagedList<ButtonPressHistoryDto>> GetAll(string tableName)
        {
            throw new NotImplementedException();
        }

        public async Task<List<ButtonPressHistory>> GetButtonPressHistories(string tableName)
        {
            var result = await _context.Set<ButtonPressHistory>().FromSqlRaw($"SELECT * FROM {tableName}").ToListAsync();
            return result;
        }

        public async Task<int> SumOutputByTimeFromDynamicTable(string tableName, long trackOutputId, TimeOnly startTime, TimeOnly endTime, DateOnly date)
        {
            var startDateTime = date.ToDateTime(startTime);
            var endDateTime = date.ToDateTime(endTime);

            string query = $@"
                SELECT SUM(Quantity)
                FROM {tableName}
                WHERE TrackOutputId = @trackOutputId
                AND CreateTime >= @startDateTime
                AND CreateTime <= @endDateTime";

            var result = await _context.ButtonPressHistories
                .FromSqlRaw(query, new { trackOutputId, startDateTime, endDateTime })
                .Select(x => (int?)x.Quantity)
                .FirstOrDefaultAsync();

            return result ?? 0;

        }

        public void Update(ButtonPressHistory buttonPressHistory)
        {
            throw new NotImplementedException();
        }
    }
}
