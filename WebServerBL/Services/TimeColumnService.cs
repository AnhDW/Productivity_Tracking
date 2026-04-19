using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection.Metadata.Ecma335;
using WebServerBL.Data;
using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Helpers;
using WebServerBL.Services.IServices;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebServerBL.Services
{
    public class TimeColumnService : ITimeColumnService
    {
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
        private readonly AppDbContext _context;
        private IMapper _mapper;

        public TimeColumnService(AppDbContext context, IMapper mapper, IDbContextFactory<AppDbContext> dbContextFactory)
        {
            _context = context;
            _mapper = mapper;
            _dbContextFactory = dbContextFactory;
        }

        public void Add(TimeColumn timeColumn)
        {
            _context.TimeColumns.Add(timeColumn);
        }

        public void Delete(TimeColumn timeColumn)
        {
            _context.TimeColumns.Remove(timeColumn);
        }

        public async Task<TimeColumn> Get(long id)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return (await context.TimeColumns.FindAsync(id))!;
        }

        public async Task<PagedList<TimeColumnDisplayDto>> GetAll(TimeColumnParams timeColumnParams)
        {
            var query = _context.TimeColumns
                .OrderBy(x => x.LineId)
                .ThenBy(x => x.StartTime)
                .ThenBy(x => x.EndTime).AsQueryable();

            if(timeColumnParams.LineId != null)
            {
                query = query.Where(x=>x.LineId == timeColumnParams.LineId);
            }

            var list = await query.AsNoTracking().Include(x => x.Line).ToListAsync(); // Lấy dữ liệu từ DB

            if (timeColumnParams.Week != null && timeColumnParams.Year != null)
            {
                list = list.Where(row =>
                {
                    var (startWeek, startYear) = GetWeekAndYear(row.StartDate);
                    var (endWeek, endYear) = GetWeekAndYear(row.EndDate);

                    // Kiểm tra nếu năm bắt đầu và năm kết thúc khác nhau (kéo dài qua năm mới)
                    if (startYear < endYear)
                    {
                        return (startYear == timeColumnParams.Year && startWeek <= timeColumnParams.Week) ||  // Tuần thuộc năm bắt đầu
                               (endYear == timeColumnParams.Year && endWeek >= timeColumnParams.Week) ||  // Tuần thuộc năm kết thúc
                               (startYear < timeColumnParams.Year && endYear > timeColumnParams.Year); // Tuần thuộc năm nằm giữa
                    }

                    // Nếu cùng năm, kiểm tra tuần có nằm trong khoảng không
                    return startYear == timeColumnParams.Year && startWeek <= timeColumnParams.Week && endWeek >= timeColumnParams.Week;
                }).ToList();

            }

            return await PagedList<TimeColumnDisplayDto>.CreateAsync(
                list.AsQueryable().AsNoTracking().ProjectTo<TimeColumnDisplayDto>(_mapper.ConfigurationProvider),
                timeColumnParams.PageNumber,
                timeColumnParams.PageSize);
        }

        private (int weekNumber, int year) GetWeekAndYear(DateOnly dateOnly)
        {
            var date = dateOnly.ToDateTime(new TimeOnly());
            var calendar = CultureInfo.InvariantCulture.Calendar;
            int weekNumber = calendar.GetWeekOfYear(date, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
            int year = date.Year;

            if (weekNumber == 1 && date.Month == 12) year++;
            else if (weekNumber >= 52 && date.Month == 1) year--;

            return (weekNumber, year);
        }

        public async Task<List<TimeColumn>> GetAll(int lineId, DateOnly date)
        {
            var dayOfWeek = date.ToDateTime(new TimeOnly(0, 0)).DayOfWeek;

            using var context = _dbContextFactory.CreateDbContext();
            return await context.TimeColumns
                .Where(x => x.LineId == lineId
                && x.StartDate <= date
                && x.EndDate >= date
                && (
                    (dayOfWeek == DayOfWeek.Monday && x.Mo) ||
                    (dayOfWeek == DayOfWeek.Tuesday && x.Tu) ||
                    (dayOfWeek == DayOfWeek.Wednesday && x.We) ||
                    (dayOfWeek == DayOfWeek.Thursday && x.Th) ||
                    (dayOfWeek == DayOfWeek.Friday && x.Fr) ||
                    (dayOfWeek == DayOfWeek.Saturday && x.Sa) ||
                    (dayOfWeek == DayOfWeek.Sunday && x.Su)
                ))
                .OrderBy(x=>x.StartTime).ToListAsync();
        }

        public void Update(TimeColumn timeColumn)
        {
            _context.TimeColumns.Update(timeColumn);
        }

        public async Task<double> TargetBySeconds(int lineId, int target, int timeOff, TimeOnly startTime, TimeOnly endTime, DateOnly date, TimeColumn timeColumn)
        {
            var totalSeconds = await TotalSeconds(lineId, date);
            var secondsTimeOff = timeOff * 60;

            var secondsInRange = timeColumn.NumberOfSeconds ?? (timeColumn.EndTime - timeColumn.StartTime).TotalSeconds;
            var ratio = secondsTimeOff / secondsInRange; // tính tỷ lệ giữa giờ nghỉ và thời gian trong khoảng
            var actualSeconds = (endTime - startTime).TotalSeconds;
            var seconds = actualSeconds - (actualSeconds * ratio);
            seconds = seconds < 0 ? 0 : seconds;
            var result = totalSeconds == 0 ? 0 : (target * seconds) / totalSeconds;

            return result;
        }

        private async Task<int> TotalSeconds(int lineId, DateOnly date)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var timeColumns = await context.TimeColumns.Where(x => x.LineId == lineId && x.StartDate <= date && x.EndDate >= date).ToListAsync();
            var totalSeconds = 0;
            foreach(var timeColumn in timeColumns)
            {
                if(await IsValidForDay(timeColumn.Id, date.ToDateTime(new TimeOnly(0, 0))))
                {
                    totalSeconds += ((int)GetSecondsByTimeColumn(timeColumn) - (timeColumn.TimeOff * 60));
                }
            }
            return totalSeconds < 0 ? 0 : totalSeconds;
        }

        public async Task<int> TotalSecondsUntilNow(int lineId, DateOnly date)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var timeColumns = await context.TimeColumns.Where(x => x.LineId == lineId && x.StartDate <= date && x.EndDate >= date)
                .OrderBy(tc => tc.StartTime)
                .ThenBy(x=>x.EndTime).ToListAsync();

            var currentTime = TimeOnly.FromDateTime(DateTime.Now);
            //var startLunchBreak = new TimeOnly(11, 30, 01);
            //var endLunchBreak = new TimeOnly(12, 15, 00);
            int totalSeconds = 0;

            foreach (var timeColumn in timeColumns)
            {
                if (await IsValidForDay(timeColumn.Id, date.ToDateTime(new TimeOnly(0, 0))))
                {

                    int timeOffSeconds = timeColumn.TimeOff * 60;
                    if (currentTime >= timeColumn.StartTime && currentTime <= timeColumn.EndTime)
                    {
                        totalSeconds += ((int)(currentTime - timeColumn.StartTime).TotalSeconds - timeOffSeconds);
                        break;
                    }
                    else if (currentTime >= timeColumn.EndTime && currentTime >= timeColumn.StartTime)
                    {
                        totalSeconds += ((int)(timeColumn.EndTime - timeColumn.StartTime).TotalSeconds - timeOffSeconds);
                    } else if (currentTime <= timeColumn.EndTime && currentTime <= timeColumn.StartTime)
                    {
                        break;
                    }
                }
            }

            return totalSeconds;
        }

        public async Task<TimeColumn> Get(string nameColumn, int lineId, DateOnly date)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return (await context.TimeColumns.FirstOrDefaultAsync(x => 
            x.NameColumn == nameColumn && 
            x.LineId == lineId && 
            x.StartDate <= date && 
            x.EndDate >= date))!;
        }

        public bool IsDateTimeInRange(DateOnly date, TimeOnly startTime, TimeOnly endTime)
        {
            var startDateTime = date.ToDateTime(startTime);
            var endDateTime = date.ToDateTime(endTime);
            var nowDateTime = DateTime.Now;
            return nowDateTime >= startDateTime && nowDateTime <= endDateTime;
        }

        public async Task<double> TargetActualBySeconds(int lineId, int target, DateOnly date)
        {
            var totalSeconds = await TotalSeconds(lineId, date);
            var seconds = await TotalSecondsUntilNow(lineId, date);
            var result = totalSeconds == 0 ? 0 : (target * seconds) / totalSeconds;

            return result;
        }

        public async Task<List<TimeColumn>> GetAll(DateOnly date)
        {
            var dayOfWeek = date.ToDateTime(new TimeOnly(0, 0)).DayOfWeek;
            using var context = _dbContextFactory.CreateDbContext();
            return await context.TimeColumns
                .Where(x=>x.StartDate <= date && 
                            x.EndDate >= date && 
                            (
                                (dayOfWeek == DayOfWeek.Monday && x.Mo) ||
                                (dayOfWeek == DayOfWeek.Tuesday && x.Tu) ||
                                (dayOfWeek == DayOfWeek.Wednesday && x.We) ||
                                (dayOfWeek == DayOfWeek.Thursday && x.Th) ||
                                (dayOfWeek == DayOfWeek.Friday && x.Fr) ||
                                (dayOfWeek == DayOfWeek.Saturday && x.Sa) ||
                                (dayOfWeek == DayOfWeek.Sunday && x.Su)
                            )).OrderBy(x=>x.StartTime).ThenBy(x=>x.EndTime)
                .ToListAsync();
        }

        public async Task<bool> IsDateInRange(string nameColumn, int lineId, DateOnly date)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return await context.TimeColumns.AnyAsync(x => x.NameColumn == nameColumn && x.StartDate <= date && x.EndDate >= date && x.LineId == lineId);
        }

        public async Task<bool> CheckNameClolumn(int lineId, string nameColumn)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return await context.TimeColumns.AnyAsync(x => x.LineId == lineId && x.NameColumn == nameColumn);
        }

        public async Task<long> TotalSeconds(int lineId, DateTime date)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var dateOnly = DateOnly.FromDateTime(date);
            var timeColumns = await context.TimeColumns.Where(x => x.LineId == lineId && x.StartDate <= dateOnly && x.EndDate >= dateOnly).ToListAsync();
            long totoalHours = 0;
            foreach (var timeColumn in timeColumns)
            {
                if (await IsValidForDay(timeColumn.Id, date))
                {
                    long timeOffHours = timeColumn.TimeOff * 60;
                    totoalHours = totoalHours + (GetSecondsByTimeColumn(timeColumn) - timeOffHours);
                }
            }

            return totoalHours;
        }

        private async Task<bool> IsValidForDay(long timeColumnId, DateTime date)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var timeColumn = await context.TimeColumns.FindAsync(timeColumnId);
            if (timeColumn == null)
            {
                return false;
            }

            DayOfWeek dayOfWeek = date.DayOfWeek;
            return dayOfWeek switch
            {
                DayOfWeek.Monday => timeColumn.Mo,
                DayOfWeek.Tuesday => timeColumn.Tu,
                DayOfWeek.Wednesday => timeColumn.We,
                DayOfWeek.Thursday => timeColumn.Th,
                DayOfWeek.Friday => timeColumn.Fr,
                DayOfWeek.Saturday => timeColumn.Sa,
                DayOfWeek.Sunday => timeColumn.Su,
                _ => false
            };
        }

        public async Task<List<TimeColumn>> GetAll(string nameColumn, DateOnly date)
        {
            return await _context.TimeColumns.Where(x => x.NameColumn == nameColumn && x.StartDate <= date && x.EndDate >= date).ToListAsync();
        }

        public double SecondsPerProduct(TimeOnly startTime, TimeOnly endTime, int quantity)
        {
            var totalSeconds = (endTime - startTime).TotalSeconds;
            return quantity == 0 ? 0 : totalSeconds / quantity;
        }

        public async Task<DateTime> SetDateTimeNow()
        {
            var now = DateTime.Now;
            var dayOfWeek = now.DayOfWeek;
            var date = DateOnly.FromDateTime(now);
            var time = TimeOnly.FromDateTime(now);
            bool checkTimeColumn = await _context.TimeColumns.AnyAsync(x =>
            x.StartTime <= time && x.EndTime >= time &&
            x.StartDate <= date && x.EndDate >= date &&
                (
                    (dayOfWeek == DayOfWeek.Monday && x.Mo) ||
                    (dayOfWeek == DayOfWeek.Tuesday && x.Tu) ||
                    (dayOfWeek == DayOfWeek.Wednesday && x.We) ||
                    (dayOfWeek == DayOfWeek.Thursday && x.Th) ||
                    (dayOfWeek == DayOfWeek.Friday && x.Fr) ||
                    (dayOfWeek == DayOfWeek.Saturday && x.Sa) ||
                    (dayOfWeek == DayOfWeek.Sunday && x.Su)
                ));

            if (checkTimeColumn)
            {
                return now;
            }
            var nearestTimeColumn = await _context.TimeColumns
            .Where(x => x.EndTime < time && x.StartDate <= date && x.EndDate >= date &&
            (
                (dayOfWeek == DayOfWeek.Monday && x.Mo) ||
                (dayOfWeek == DayOfWeek.Tuesday && x.Tu) ||
                (dayOfWeek == DayOfWeek.Wednesday && x.We) ||
                (dayOfWeek == DayOfWeek.Thursday && x.Th) ||
                (dayOfWeek == DayOfWeek.Friday && x.Fr) ||
                (dayOfWeek == DayOfWeek.Saturday && x.Sa) ||
                (dayOfWeek == DayOfWeek.Sunday && x.Su)
            ))
                .OrderByDescending(x => x.EndTime)
                .FirstOrDefaultAsync();
            if (nearestTimeColumn != null)
            {
                var adjustedTime = nearestTimeColumn.EndTime > new TimeOnly(0, 0, 0)
                ? nearestTimeColumn.EndTime.Add(TimeSpan.FromSeconds(-1))
                : new TimeOnly(0, 0, 0);
                return new DateTime(now.Year, now.Month, now.Day, adjustedTime.Hour, adjustedTime.Minute, adjustedTime.Second -1);
            }
            return now;
        }

        public async Task<List<TimeColumn>> GetAll(int lineId, int week, int year)
        {
            var timeColumns = await _context.TimeColumns.Where(x=>x.LineId==lineId).ToListAsync();

            return timeColumns.Where(row =>
            {
                var (startWeek, startYear) = GetWeekAndYear(row.StartDate);
                var (endWeek, endYear) = GetWeekAndYear(row.EndDate);

                // Kiểm tra nếu năm bắt đầu và năm kết thúc khác nhau (kéo dài qua năm mới)
                if (startYear < endYear)
                {
                    return (startYear == year && startWeek <= week) ||  // Tuần thuộc năm bắt đầu
                           (endYear == year && endWeek >= week) ||  // Tuần thuộc năm kết thúc
                           (startYear < year && endYear > year); // Tuần thuộc năm nằm giữa
                }

                // Nếu cùng năm, kiểm tra tuần có nằm trong khoảng không
                return startYear == year && startWeek <= week && endWeek >= week;
            }).ToList();
        }
    
        private long GetSecondsByTimeColumn(TimeColumn timeColumn)
        {
            if(timeColumn.NumberOfSeconds != null)
            {
                return timeColumn.NumberOfSeconds.Value;
            }
            return (long)(timeColumn.EndTime - timeColumn.StartTime).TotalSeconds;
        }

        public async Task<List<TimeColumn>> GetAll(int lineId)
        {
            return await _context.TimeColumns.Where(x => x.LineId == lineId).ToListAsync();
        }
    }
}
