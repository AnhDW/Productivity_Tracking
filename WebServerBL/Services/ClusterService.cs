using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using System.ComponentModel.DataAnnotations;
using WebServerBL.Data;
using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Helpers;
using WebServerBL.Services.IServices;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace WebServerBL.Services
{
    public class ClusterService : IClusterService
    {
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
        private readonly AppDbContext _context;
        private IMapper _mapper;

        public ClusterService(AppDbContext context, IMapper mapper, IDbContextFactory<AppDbContext> dbContextFactory)
        {
            _context = context;
            _mapper = mapper;
            _dbContextFactory = dbContextFactory;
        }

        public void Add(Cluster cluster)
        {
            _context.Clusters.Add(cluster);
        }

        public async Task<bool> CheckClusterCode(string clusterCode)
        {
            return await _context.Clusters.AnyAsync(x => x.ClusterCode == clusterCode);
        }

        public async Task<bool> CheckClusterName(int lineId, string clusterName)
        {
            return await _context.Clusters.AnyAsync(x => x.LineId == lineId && x.Name == clusterName);
        }

        public void Delete(Cluster cluster)
        {
            _context.Clusters.Remove(cluster);
        }

        public async Task<Cluster> Get(int id)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return (await context.Clusters.FindAsync(id))!;
        }

        public async Task<PagedList<ClusterDto>> GetAll(ClusterParams clusterParams)
        {
            var query = _context.Clusters
                .OrderBy(x=>x.LineId)
                .ThenBy(x=>x.SerialNumber).AsQueryable();

            if(clusterParams.LineId != null && clusterParams.LineId != 0)
            {
                query = query.Where(x => x.LineId == clusterParams.LineId);
            }

            return await PagedList<ClusterDto>.CreateAsync(
                query.AsNoTracking().ProjectTo<ClusterDto>(_mapper.ConfigurationProvider),
                clusterParams.PageNumber,
                clusterParams.PageSize);
        }

        public async Task<Cluster> GetByLightBox(string deviceIp)
        {
            return (await _context.Clusters.FirstOrDefaultAsync(x => x.LightBoxIp == deviceIp))!;
        }

        public async Task<Cluster> GetByLightBoxAsync(string deviceIp)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return (await context.Clusters.FirstOrDefaultAsync(x => x.LightBoxIp == deviceIp))!;
        }


        public async Task<Cluster> GetClusterName(int lineId, string clusterName)
        {
            return (await _context.Clusters.FirstOrDefaultAsync(x => x.LineId == lineId && x.Name == clusterName))!;
        }

        public async Task<List<Cluster>> GetClusters()
        {
            return await _context.Clusters.ToListAsync();
        }

        public async Task<List<Cluster>> GetClusters(int lineId)
        {
            return await _context.Clusters.Where(x => x.LineId == lineId).ToListAsync();
        }

        public async Task<Cluster> GetLastCluster(int lineId)
        {
            return (await _context.Clusters.Where(x => x.LineId == lineId)
                .OrderByDescending(x => x.SerialNumber)
                .FirstOrDefaultAsync())!;
        }

        public async Task<int> NumberOfClustersInLine(int lineId)
        {
            return await _context.Clusters.AsNoTracking().Where(x=>x.LineId == lineId).CountAsync();
        }

        public void Update(Cluster cluster)
        {
            _context.Clusters.Update(cluster);
        }
    }
}
