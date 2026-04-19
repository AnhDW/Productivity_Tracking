using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using WebServerBL.Data;
using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Helpers;
using WebServerBL.Services.IServices;

namespace WebServerBL.Services
{
    public class TrackOutputService : ITrackOutputService
    {
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
        private readonly AppDbContext _context;
        private IMapper _mapper;

        public TrackOutputService(AppDbContext context, IMapper mapper, IDbContextFactory<AppDbContext> dbContextFactory)
        {
            _context = context;
            _mapper = mapper;
            _dbContextFactory = dbContextFactory;
        }

        public void Add(TrackOutput trackOutput)
        {
            _context.TrackOutputs.Add(trackOutput);
        }

        public void AddRange(List<TrackOutput> trackOutputs)
        {
            _context.TrackOutputs.AddRange(trackOutputs);
        }

        public async Task<bool> CheckClusterDiagram(PromulgateDto promulgateDto)
        {
            var date = promulgateDto.Date ?? DateTime.Now.Date;
            return await _context.TrackOutputs.AnyAsync(x=>x.ClusterDiagramId==promulgateDto.ClusterDiagramId && x.Date.Date == date);
        }

        public async Task<bool> CheckDetail(int clusterId, int detailId, DateTime date)
        {
            return await _context.TrackOutputs.AnyAsync(x => x.ClusterId == clusterId && x.DetailId == detailId && x.Date.Date == date.Date);
        }

        public void Delete(TrackOutput trackOutput)
        {
            _context.TrackOutputs.Remove(trackOutput);
        }

        public void DeleteRange(List<TrackOutput> trackOutputs)
        {
            _context.TrackOutputs.RemoveRange(trackOutputs);
        }

        public async Task<TrackOutput> Get(long id)
        {
            return (await _context.TrackOutputs.Include(x => x.Cluster).FirstOrDefaultAsync(x => x.Id == id))!;
        }

        public async Task<TrackOutput> Get(int clusterId, int detailId, DateTime date)
        {
            return (await _context.TrackOutputs.FirstOrDefaultAsync(x => x.ClusterId == clusterId && x.DetailId == detailId && x.Date.Date == date.Date))!;
        }

        public async Task<PagedList<TrackOutputResultDto>> GetAll(TrackOutputParams trackOutputParams)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var query = _context.TrackOutputs.Include(x => x.Cluster).ThenInclude(x => x.Line)
                .Include(x => x.Detail)
                .ToList();

            if(trackOutputParams.LineId != null)
            {
                query = query.Where(x => x.Cluster.LineId == trackOutputParams.LineId).ToList();
            }

            if(trackOutputParams.ClusterId != null)
            {
                query = query.Where(x=>x.ClusterId==trackOutputParams.ClusterId).ToList();
            }

            if(trackOutputParams.Date != null)
            {
                query = query.Where(x => x.Date.Date == trackOutputParams.Date.Value.Date).ToList();
            }

            if (trackOutputParams.FilterByLineIds != null && trackOutputParams.FilterByLineIds.Count > 0)
            {
                query = query.Where(x => trackOutputParams.FilterByLineIds.Contains(x.Cluster.LineId)).ToList();
            }

            //query = query
            //    .Include(x => x.ClusterDiagram)
            //    .ThenInclude(x => x.Cluster)
            //    .ThenInclude(x => x.Line);
            query = query.OrderBy(x => x.Cluster.Line.SerialNumber)
                .ThenBy(x => x.Cluster.SerialNumber)
                .ThenBy(x => x.SerialNumber).ThenBy(x => x.Date).ToList();

            return await PagedList<TrackOutputResultDto>.CreateAsync(
                query.AsQueryable().AsNoTracking().ProjectTo<TrackOutputResultDto>(_mapper.ConfigurationProvider),
                trackOutputParams.PageNumber,
                trackOutputParams.PageSize);
        }

        public async Task<List<TrackOutput>> GetAll(long clusterDiagramId, DateTime date)
        {
            return await _context.TrackOutputs.Where(x => x.ClusterDiagramId == clusterDiagramId && x.Date.Date == date.Date).ToListAsync();
        }

        public async Task<List<TrackOutputResultDto>> GetChartCluster(int lineId, DateTime date)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return _mapper.Map<List<TrackOutputResultDto>>(await context.TrackOutputs
                .Include(x=>x.Cluster)
                .Include(x => x.Detail)
                .OrderBy(x=>x.Cluster.SerialNumber).ThenBy(x=>x.SerialNumber)
                .Where(x => x.Date.Date == date.Date && x.Cluster.LineId == lineId)
                .ToListAsync());
        }

        public async Task<List<TrackOutputResultDto>> GetChartDetail(int clusterId, DateTime date)
        {
            return _mapper.Map<List<TrackOutputResultDto>>(await _context.TrackOutputs
                .Include(x => x.Cluster)
                .Include(x => x.Detail)
                .Where(x => x.Date.Date == date.Date && x.ClusterId == clusterId)
                .ToListAsync());
        }

        public async Task<List<TrackOutputResultDto>> GetChartLine(DateTime date)
        {
            return _mapper.Map<List<TrackOutputResultDto>>(await _context.TrackOutputs
                .Include(x => x.Cluster)
                .Include(x => x.Detail)
                .Where(x => x.Date.Date == date.Date)
                .ToListAsync());
        }

        public async Task<List<TrackOutputResultDto>> GetChartLineByMonth(int lineId, int month, int year)
        {
            return _mapper.Map<List<TrackOutputResultDto>>(await _context.TrackOutputs
                .Include(x => x.Cluster)
                .Include(x => x.Detail)
                .Where(x => 
                x.Date.Month == month &&
                x.Date.Year == year &&
                x.Cluster.LineId == lineId)
                .ToListAsync());
        }
        
        public async Task<List<TrackOutputResultDto>> GetChartByMonth(int month, int year)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return _mapper.Map<List<TrackOutputResultDto>>(await context.TrackOutputs
                .Include(x => x.Cluster)
                .Include(x => x.Detail)
                .Where(x =>
                x.Date.Month == month &&
                x.Date.Year == year)
                .ToListAsync());
        }

        public async Task<TrackOutputResultDto> GetLastDetail(int clusterId, DateTime date)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var result = await context.TrackOutputs
                .Where(x => x.ClusterId == clusterId && x.Date.Date == date.Date).Include(x => x.Detail)
                .OrderByDescending(x => x.SerialNumber).FirstOrDefaultAsync();
            if (result != null)
            {
                return _mapper.Map<TrackOutputResultDto>(result);
            }
            return new TrackOutputResultDto();
        }

        public void Update(TrackOutput trackOutput)
        {
            _context.TrackOutputs.Update(trackOutput);
        }

        public void UpdateRange(List<TrackOutput> trackOutputs)
        {
            _context.TrackOutputs.UpdateRange(trackOutputs);
        }

        public async Task<TrackOutput> GetByLine(int lineId, int detailId, DateTime date)
        {
            return (await _context.TrackOutputs
                .Include(x => x.Cluster)
                .FirstOrDefaultAsync(x => x.Cluster.LineId == lineId && x.DetailId == detailId && x.Date.Date == date.Date))!;
        }

        public async Task<List<TrackOutputResultDto>> GetByLineId(int lineId, DateTime startDate, DateTime endDate)
        {
            return _mapper.Map<List<TrackOutputResultDto>>(await _context.TrackOutputs
                .Include(x => x.Cluster)
                .Include(x => x.Detail)
                .Where(x => x.Date.Date >= startDate.Date 
                && x.Date.Date <= endDate.Date
                && x.Cluster.LineId == lineId)
                .ToListAsync());
        }

        public async Task<int> GetLastCluster(int lineId, DateTime date)
        {
            using var context = _dbContextFactory.CreateDbContext(); 
            var result = await context.TrackOutputs.Include(x => x.Cluster).Where(x => x.Cluster.LineId == lineId && x.Date.Date==date.Date).ToListAsync();
            if (result.Count == 0)
            {
                return 0;
            }
            var cluster = result.OrderByDescending(x => x.Cluster.SerialNumber).FirstOrDefault();

            return cluster.ClusterId;
        }

        public async Task<List<TrackOutput>> GetByClusterIdForDate(long clusterId, DateTime date)
        {
            return await _context.TrackOutputs.Where(x => x.ClusterId == clusterId && x.Date == date).OrderBy(x => x.SerialNumber).ToListAsync();
        }

        public async Task<TrackOutput> GetBySerialNumber(int clusterId, int serialNumber, DateTime date)
        {
            return (await _context.TrackOutputs.FirstOrDefaultAsync(x => x.ClusterId == clusterId && x.SerialNumber == serialNumber && x.Date.Date == date.Date))!;
        }

        public async Task<bool> CheckMaxSerialNumber(int clusterId, int serialNumber, DateTime date)
        {
            var result = await _context.TrackOutputs.Where(x => x.ClusterId == clusterId && x.Date.Date == date.Date).ToListAsync();
            return serialNumber >= result.Max(x => x.SerialNumber);
        }

        public async Task<TrackOutput> Get(string ip)
        {
            return (await _context.TrackOutputs.Include(x=>x.Cluster).FirstOrDefaultAsync(x => x.DeviceIp == ip && x.Date.Date == DateTime.Now.Date))!;
        }

        public async Task<List<TrackOutput>> GetAll(DateTime date)
        {
            return (await _context.TrackOutputs.Include(x => x.Cluster).Include(x=>x.Detail).Where(x => x.Date == date.Date).ToListAsync());
        }

        public async Task<bool> CheckClusterExists(int clusterId, DateTime date)
        {
            var context = _dbContextFactory.CreateDbContext();
            return await context.TrackOutputs.AnyAsync(x=>x.Date.Date == date.Date && x.ClusterId == clusterId);
        }

        public async Task<bool> CheckLastDetail(int clusterId, DateTime date)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var result = await context.TrackOutputs.Include(x => x.Cluster)
                .Where(x => x.ClusterId == clusterId && x.Date.Date == date.Date)
                .OrderByDescending(x => x.SerialNumber).FirstOrDefaultAsync();
            if (result != null)
            {
                return true;
            }
            return false;
        }

        public async Task<int> MaxSerialNumber(int clusterId, DateTime date)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var maxSerialNumber = await context.TrackOutputs
                .Where(x => x.ClusterId == clusterId && x.Date.Date == date.Date)
                .Select(x => (int?)x.SerialNumber)
                .MaxAsync();
            return maxSerialNumber ?? 0;
        }

        public async Task<DateTime> GetDayBefore(DateTime date)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var previousDate = await context.TrackOutputs
                .Where(x => x.Date < date)
                .OrderByDescending(x => x.Date)
                .Select(x => x.Date)
                .FirstOrDefaultAsync();

            return previousDate;
        }

        public async Task<bool> CheckDetailInCluster(int clusterId, int detailId, DateTime date)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return await context.TrackOutputs.AnyAsync(x => x.ClusterId == clusterId && x.DetailId == detailId && x.Date == date);
        }

        public async Task<List<TrackOutput>> GetByClusterIdsForDate(List<int> clusterIds, DateTime date)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var result = await context.TrackOutputs.ToListAsync();
            return result.Where(x=>x.Date == date && clusterIds.Contains(x.ClusterId)).ToList();
        }

        public async Task<TrackOutput> GetTheDayBefore(long id, DateTime date)
        {
            var trackOutput = await _context.TrackOutputs.FindAsync(id);
            var result = await _context.TrackOutputs.FirstOrDefaultAsync(x => x.ClusterId == trackOutput.ClusterId && x.DetailId == trackOutput.DetailId && x.Date == date);
            return result;
        }

        public async Task<List<TrackOutputResultDto>> GetLastDetailsByLines(List<int> lineIds, DateTime date)
        {
            var trackOutputs = await _context.TrackOutputs.Include(x => x.Cluster)
                .Include(x => x.Detail).Where(x=>x.Date.Date == date.Date)
                .ToListAsync();
            trackOutputs = trackOutputs.Where(x => lineIds.Contains(x.Cluster.LineId)).ToList();

            var lastClusters = trackOutputs
                .GroupBy(x => x.Cluster.LineId)
                .Select(g => g.OrderByDescending(x => x.Cluster.SerialNumber).First().ClusterId)
                .ToHashSet();

            var lastDetails = trackOutputs
                .Where(x => lastClusters.Contains(x.ClusterId))
                .GroupBy(x => x.ClusterId)
                .Select(g => g.OrderByDescending(x => x.SerialNumber).First())
                .ToList();

            return _mapper.Map<List<TrackOutputResultDto>>(lastDetails);
        }
    }
}
