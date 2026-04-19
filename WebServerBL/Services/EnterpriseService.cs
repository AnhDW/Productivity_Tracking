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
    public class EnterpriseService : IEnterpriseService
    {
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
        private readonly AppDbContext _context;
        private IMapper _mapper;
        public EnterpriseService(AppDbContext context, IMapper mapper, IDbContextFactory<AppDbContext> dbContextFactory)
        {
            _context = context;
            _mapper = mapper;
            _dbContextFactory = dbContextFactory;
        }

        public void Add(Enterprise enterprise)
        {
            _context.Enterprises.Add(enterprise);
        }

        public Task<bool> CheckEnterpriseById(int id)
        {
            return _context.Enterprises.AnyAsync(x => x.Id == id);
        }

        public void Delete(Enterprise enterprise)
        {
            _context.Enterprises.Remove(enterprise);
        }

        public Task<PagedList<EnterpriseDto>> GetAll(EnterpriseParams enterpriseParams)
        {
            var query = _context.Enterprises.AsQueryable();
            return PagedList<EnterpriseDto>.CreateAsync(
                query.AsNoTracking().ProjectTo<EnterpriseDto>(_mapper.ConfigurationProvider),
                enterpriseParams.PageNumber,
                enterpriseParams.PageSize);
        }

        public async Task<List<Enterprise>> GetAll()
        {
            return await _context.Enterprises.ToListAsync();
        }

        public async Task<Enterprise> GetById(int id)
        {
            return (await _context.Enterprises.FindAsync(id))!;
        }

        public async Task<List<Enterprise>> GetEnterprisesByFactoryId(int fatoryId)
        {
            return await _context.Enterprises.Where(x => x.FactoryId == fatoryId).ToListAsync();
        }

        public async Task<List<Enterprise>> GetEnterprisesByIds(List<int> id)
        {
            var result = await _context.Enterprises.ToListAsync();
            return result.Where(x => id.Contains(x.Id)).ToList();
        }

        public void Update(Enterprise enterprise)
        {
            _context.Enterprises.Update(enterprise);
        }
    }
}
