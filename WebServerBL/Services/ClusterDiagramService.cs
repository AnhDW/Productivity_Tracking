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
    public class ClusterDiagramService : IClusterDiagramService
    {
        private readonly AppDbContext _context;
        private IMapper _mapper;

        public ClusterDiagramService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public void Add(ClusterDiagram clusterDiagram)
        {
            _context.ClusterDiagrams.Add(clusterDiagram);
        }

        public async Task<bool> CheckClusterDiagramName(int clusterId, string clusterDiagramName)
        {
            return await _context.ClusterDiagrams.AnyAsync(x => x.ClusterId == clusterId && x.Name == clusterDiagramName);
        }

        public void Delete(ClusterDiagram clusterDiagram)
        {
            _context.ClusterDiagrams.Remove(clusterDiagram);
        }

        public async Task<ClusterDiagram> Get(long id)
        {
            return (await _context.ClusterDiagrams.FindAsync(id))!;
        }

        public async Task<PagedList<ClusterDiagramDisplayDto>> GetAll(ClusterDiagramParams clusterDiagramParams)
        {
            var query = _context.ClusterDiagrams.AsQueryable();
            if(clusterDiagramParams.ClusterId != null && clusterDiagramParams.ClusterId != 0)
            {
                query = query.Where(x => x.ClusterId == clusterDiagramParams.ClusterId);
            }
            return await PagedList<ClusterDiagramDisplayDto>.CreateAsync(
                query.AsNoTracking().ProjectTo<ClusterDiagramDisplayDto>(_mapper.ConfigurationProvider),
                clusterDiagramParams.PageNumber,
                clusterDiagramParams.PageSize);
        }

        public async Task<List<ClusterDiagram>> GetAll()
        {
            return await _context.ClusterDiagrams.Where(x => x.IsChoose == true).ToListAsync();
        }

        public async Task<List<ClusterDiagram>> GetAll(int clusterId)
        {
            return await _context.ClusterDiagrams.Where(x=>x.ClusterId == clusterId).ToListAsync();
        }

        public void Update(ClusterDiagram clusterDiagram)
        {
            _context.ClusterDiagrams.Update(clusterDiagram);
        }
    }
}
