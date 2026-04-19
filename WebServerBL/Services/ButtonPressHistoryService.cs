using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using WebServerBL.Data;
using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Helpers;
using WebServerBL.Services.IServices;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebServerBL.Services
{
    public class ButtonPressHistoryService : IButtonPressHistoryService
    {
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
        private readonly AppDbContext _context;
        private IMapper _mapper;

        public ButtonPressHistoryService(AppDbContext context, IMapper mapper, IDbContextFactory<AppDbContext> dbContextFactory)
        {
            _context = context;
            _mapper = mapper;
            _dbContextFactory = dbContextFactory;
        }

        public void Add(ButtonPressHistory buttonPressHistory)
        {
            _context.ButtonPressHistories.Add(buttonPressHistory);
        }

        public async Task CreateTableIfNotExistsAsync(string tableName)
        {
            string createTableQuery = $@"
                CREATE TABLE {tableName} (
                    Id BIGINT PRIMARY KEY IDENTITY(1,1),
                    TrackOutputId BIGINT,
                    Quantity INT,
                    Output INT,
                    CreateTime DATETIME DEFAULT CURRENT_TIMESTAMP
                )";

            using (var command = _context.Database.GetDbConnection().CreateCommand())
            {
                command.CommandText = createTableQuery;
                await command.ExecuteNonQueryAsync();
            }
        }

        public string CreateTableName(DateTime date)
        {
            return $"ButtonPressHistories_{date.Month}_{date.Year}";
        }

        public void Delete(ButtonPressHistory buttonPressHistory)
        {
            _context.ButtonPressHistories.Remove(buttonPressHistory);
        }

        public async Task<ButtonPressHistory> Get(long id)
        {
            return (await _context.ButtonPressHistories.FindAsync(id))!;
        }

        public async Task<PagedList<ButtonPressHistoryDto>> GetAll(ButtonPressHistoryParams buttonPressHistoryParams)
        {
            var query = _context.ButtonPressHistories.AsQueryable();

            if (buttonPressHistoryParams.TrackOutId != null)
            {
                query = query.Where(x => x.TrackOutputId == buttonPressHistoryParams.TrackOutId);
            }

            return await PagedList<ButtonPressHistoryDto>.CreateAsync(
                query.AsNoTracking().ProjectTo<ButtonPressHistoryDto>(_mapper.ConfigurationProvider),
                buttonPressHistoryParams.PageNumber,
                buttonPressHistoryParams.PageSize);
        }

        public async Task<List<ButtonPressHistory>> GetAllByTimeColumn(long trackOutputId, DateTime start, DateTime end)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return await context.ButtonPressHistories.Where(x => x.TrackOutputId == trackOutputId &&
            x.CreateTime >= start &&
            x.CreateTime <= end).ToListAsync();
        }

        public async Task<List<ButtonPressHistoryDto>> GetButtonPressHistories(string tableName)
        {
            var query = $@"SELECT * FROM {tableName}";

            return await _context.ButtonPressHistories
                .FromSqlRaw(query)
                .AsNoTracking()
                .ProjectTo<ButtonPressHistoryDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<List<TimeDifferencesDto>> GetTimeDifferences(long trackOutputId, DateTime startTime, DateTime endTime)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var buttonPressHistories = await context.ButtonPressHistories.Where(x => x.TrackOutputId == trackOutputId && x.CreateTime >= startTime && x.CreateTime <= endTime).ToListAsync();
            var result = buttonPressHistories.Select((x, index) => new TimeDifferencesDto
            {
                ButtunPressHistoryId = x.Id,
                CreateTime = x.CreateTime,
                PreviousCreateTime = index > 0 ? buttonPressHistories[index - 1].CreateTime : null,
                TimeDifferenceInSeconds = index > 0 ?            
                (x.CreateTime - buttonPressHistories[index - 1].CreateTime).TotalSeconds : null
            }).ToList();

            return result;
        }

        public void MapTableName(string tableName)
        {
            //_context.ButtonPressHistoriesTableName = tableName;
        }

        public async Task<int> SumOutputByTime(long trackOutputId, TimeOnly startTime, TimeOnly endTime, DateOnly date)
        {
            var startDateTime = date.ToDateTime(startTime);
            var endDateTime = date.ToDateTime(endTime);

            using var context = _dbContextFactory.CreateDbContext();
            var totalQuantity = await context.ButtonPressHistories
                .Where(x => x.TrackOutputId == trackOutputId &&
                            x.CreateTime >= startDateTime &&
                            x.CreateTime < endDateTime)
                .SumAsync(x => x.Quantity);

            return totalQuantity;
        }

        public async Task<int> SumListOutputByTime(List<long> trackOutputIds, TimeOnly startTime, TimeOnly endTime, DateOnly date)
        {
            //lấy danh sách trackOutput => có được lineId, date
            //lấy danh sách timeColumn theo ngày, lineIds, nameColumn 
            //lấy danh sách buttonPressHistory theo timeColumnIds, trackOutputIds

            var startDateTime = date.ToDateTime(startTime);
            var endDateTime = date.ToDateTime(endTime);

            using var context = _dbContextFactory.CreateDbContext();
            var totalQuantity = await context.ButtonPressHistories
                .Where(x => trackOutputIds.Contains(x.TrackOutputId) &&
                            x.CreateTime >= startDateTime &&
                            x.CreateTime < endDateTime)
                .SumAsync(x => x.Quantity);

            return totalQuantity;
        }

        public async Task<bool> TableExistsAsync(string tableName)
        {
            var query = $@"
            SELECT COUNT(*)
            FROM information_schema.tables
            WHERE table_name = '{tableName}'";

            using (var command = _context.Database.GetDbConnection().CreateCommand())
            {
                command.CommandText = query;
                await _context.Database.OpenConnectionAsync();

                var result = await command.ExecuteScalarAsync();
                return Convert.ToInt32(result) > 0;
            }
        }

        public void Update(ButtonPressHistory buttonPressHistory)
        {
            _context.ButtonPressHistories.Update(buttonPressHistory);
        }

        public async Task<int> SumOutputByDate(long trackOutputId)
        {
            var trackOutput = await _context.TrackOutputs.Include(x=>x.Cluster).FirstOrDefaultAsync(x=>x.Id==trackOutputId);
            if (trackOutput == null)
            {
                return 0;
            }
            var date = DateOnly.FromDateTime(trackOutput.Date);
            var lineId = trackOutput.Cluster.Id;
            var timeColumns = await _context.TimeColumns.Where(x => x.LineId == lineId && x.StartDate <= date && x.EndDate >= date).ToListAsync();
            var result = new List<int>();
            foreach (var timeColumn in timeColumns)
            {
                var SumOutputByTime = _context.ButtonPressHistories.Where(x => x.TrackOutputId == trackOutputId &&
                            x.CreateTime >= date.ToDateTime(timeColumn.StartTime) &&
                            x.CreateTime < date.ToDateTime(timeColumn.EndTime)).Sum(x => x.Quantity);
                result.Add(SumOutputByTime);
            }

            return result.Sum();
        }
    }
}
