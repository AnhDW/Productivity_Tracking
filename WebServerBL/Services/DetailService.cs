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
    public class DetailService : IDetailService
    {
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
        private readonly AppDbContext _context;
        private IMapper _mapper;

        public DetailService(AppDbContext context, IMapper mapper, IDbContextFactory<AppDbContext> dbContextFactory)
        {
            _context = context;
            _mapper = mapper;
            _dbContextFactory = dbContextFactory;
        }

        public void Add(Detail detail)
        {
            _context.Details.Add(detail);
        }

        public async Task<bool> CheckDetailCode(string detailCode)
        {
            return await _context.Details.AnyAsync(x=>x.DetailCode == detailCode);
        }

        public async Task<bool> CheckDetailName(string detailName)
        {
            return await _context.Details.AnyAsync(x => x.Name.ToLower() == detailName.ToLower());
        }

        public void Delete(Detail detail)
        {
            _context.Details.Remove(detail);
        }

        public async Task<Detail> Get(int id)
        {
            return (await _context.Details.FindAsync(id))!;
        }

        public async Task<Detail> Get(string detailName)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return (await context.Details.FirstOrDefaultAsync(x=>x.Name==detailName))!;
        }

        public async Task<PagedList<DetailDto>> GetAll(DetailParams detailParams)
        {
            var query = _context.Details.AsQueryable();
            if (detailParams.Name != null && detailParams.Name != "")
            {
                query = query.Where(x => x.Name.Contains(detailParams.Name));
            }
            return await PagedList<DetailDto>.CreateAsync(
                query.AsNoTracking().ProjectTo<DetailDto>(_mapper.ConfigurationProvider),
                detailParams.PageNumber,
                detailParams.PageSize);
        }

        public async Task<List<Detail>> GetAll(int clusterId, DateTime date)
        {
            var trackOutputs = await _context.TrackOutputs.Include(x=>x.Detail).Where(x => x.ClusterId == clusterId && x.Date.Date == date.Date).ToListAsync();
            var details = trackOutputs.Select(x => x.Detail).ToList();
            return details;
        }

        public async Task<List<Detail>> GetAll()
        {
            return await _context.Details.ToListAsync();
        }

        public void Update(Detail detail)
        {
            _context.Details.Update(detail);
        }
    }
}
