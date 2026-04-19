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
    public class LineService : ILineService
    {
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
        private readonly AppDbContext _context;
        private IMapper _mapper;

        public LineService(AppDbContext context, IMapper mapper, IDbContextFactory<AppDbContext> dbContextFactory)
        {
            _context = context;
            _mapper = mapper;
            _dbContextFactory = dbContextFactory;
        }

        public void Add(Line line)
        {
            _context.Lines.Add(line);
        }

        public async Task<bool> CheckLineCode(int serialNumber)
        {
            return await _context.Lines.AnyAsync(x => x.SerialNumber == serialNumber);
        }

        public async Task<bool> CheckLineName(string lineName, int? enterpriseId)
        {
            return await _context.Lines.AnyAsync(x => x.Name == lineName && x.EnterpriseId == enterpriseId);
        }

        public void Delete(Line line)
        {
            _context.Lines.Remove(line);
        }

        public async Task<Line> Get(int id)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return (await context.Lines.FindAsync(id))!;
        }

        public async Task<PagedList<LineDto>> GetAll(LineParams lineParams)
        {
            var query = _context.Lines.AsQueryable();

            return await PagedList<LineDto>.CreateAsync(
                query.AsNoTracking().ProjectTo<LineDto>(_mapper.ConfigurationProvider),
                lineParams.PageNumber,
                lineParams.PageSize);
        }

        public async Task<Line> GetByLineCode(int lineCode)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return (await context.Lines.FirstOrDefaultAsync(x=>x.SerialNumber == lineCode))!;
        }

        public async Task<List<Line>> GetLinesByEnterpriseId(int? enterpriseId)
        {
            return await _context.Lines.Where(x=>x.EnterpriseId==enterpriseId).ToListAsync();
        }

        public async Task<List<Line>> GetLines()
        {
            return await _context.Lines.ToListAsync();
        }

        public async Task<List<Line>> GetLines(List<int> lineIds)
        {
            var lines =  await _context.Lines.ToListAsync();
            return lines.Where(x => lineIds.Contains(x.Id)).ToList();
        }

        public void Update(Line line)
        {
            _context.Lines.Update(line);
        }
    }
}
