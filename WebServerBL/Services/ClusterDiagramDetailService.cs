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
    public class ClusterDiagramDetailService : IClusterDiagramDetailService
    {
        private readonly AppDbContext _context;
        private IMapper _mapper;

        public ClusterDiagramDetailService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public void Add(ClusterDiagramDetail clusterDiagramDetail)
        {
            _context.ClusterDiagramDetails.Add(clusterDiagramDetail);
        }

        public void Delete(ClusterDiagramDetail clusterDiagramDetail)
        {
            _context.ClusterDiagramDetails.Remove(clusterDiagramDetail);
        }

        public void DeleteRange(List<ClusterDiagramDetail> clusterDiagramDetails)
        {
            _context.ClusterDiagramDetails.RemoveRange(clusterDiagramDetails);
        }

        public async Task<ClusterDiagramDetail> Get(long id)
        {
            return (await _context.ClusterDiagramDetails.FindAsync(id))!;
        }

        public async Task<ClusterDiagramDetail> Get(string ip)
        {
            return (await _context.ClusterDiagramDetails.Include(x=>x.ClusterDiagram)
                .FirstOrDefaultAsync(x=>x.DeviceCode == ip && x.ClusterDiagram.IsChoose))!;
        }

        public async Task<ClusterDiagramDetail> Get(long clusterDiagramId, int detailId)
        {
            return (await _context.ClusterDiagramDetails.FirstOrDefaultAsync(x => x.ClusterDiagramId == clusterDiagramId && x.DetailId == detailId))!;
        }

        public async Task<PagedList<ClusterDiagramDetailDto>> GetAll(ClusterDiagramDetailParams clusterDiagramDetailParams)
        {
            var query = _context.ClusterDiagramDetails.OrderBy(x=>x.SerialNumber).AsQueryable();

            if (clusterDiagramDetailParams.ClusterDiagramId != null && clusterDiagramDetailParams.ClusterDiagramId != 0)
            {
                query = query.Where(x => x.ClusterDiagramId == clusterDiagramDetailParams.ClusterDiagramId);
            }

            return await PagedList<ClusterDiagramDetailDto>.CreateAsync(
                query.AsNoTracking().ProjectTo<ClusterDiagramDetailDto>(_mapper.ConfigurationProvider),
                clusterDiagramDetailParams.PageNumber,
                clusterDiagramDetailParams.PageSize);
        }

        public async Task<List<ClusterDiagramDetail>> GetAll()
        {
            return await _context.ClusterDiagramDetails.ToListAsync();
        }

        public async Task<List<ClusterDiagramDetail>> GetByClusterDiagramId(long clusterDiagramId)
        {
            return await _context.ClusterDiagramDetails.Where(x => x.ClusterDiagramId == clusterDiagramId).OrderBy(x => x.SerialNumber).ToListAsync();
        }

        public async Task<ClusterDiagramDetail> GetBySerialNumber(long clusterDiagramId, int serialNumber)
        {
            return (await _context.ClusterDiagramDetails.FirstOrDefaultAsync(x => x.ClusterDiagramId == clusterDiagramId && x.SerialNumber == serialNumber))!;
        }

        public void Update(ClusterDiagramDetail clusterDiagramDetail)
        {
            _context.ClusterDiagramDetails.Update(clusterDiagramDetail);
        }
    }
}
