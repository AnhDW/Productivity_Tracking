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
    public class FactoryService : IFactoryService
    {
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
        private readonly AppDbContext _context;
        private IMapper _mapper;

        public FactoryService(IDbContextFactory<AppDbContext> dbContextFactory, AppDbContext context, IMapper mapper)
        {
            _dbContextFactory = dbContextFactory;
            _context = context;
            _mapper = mapper;
        }

        public void Add(Factory factory)
        {
            _context.Factories.Add(factory);
        }

        public Task<bool> CheckFactoryCode(string code)
        {
            return _context.Factories.AnyAsync(x => x.Code == code);
        }

        public Task<bool> CheckFactoryName(string name)
        {
            return _context.Factories.AnyAsync(x => x.Name == name);
        }

        public void Delete(Factory factory)
        {
            _context.Factories.Remove(factory);
        }

        public Task<PagedList<FactoryDto>> GetAll(FactoryParams factoryParams)
        {
            var query = _context.Factories.AsQueryable();

            return PagedList<FactoryDto>.CreateAsync(
                query.AsNoTracking().ProjectTo<FactoryDto>(_mapper.ConfigurationProvider),
                factoryParams.PageNumber,
                factoryParams.PageSize);
        }

        public async Task<List<Factory>> GetAll()
        {
            return await _context.Factories.ToListAsync();
        }

        public async Task<Factory> GetById(int id)
        {
            return (await _context.Factories.FindAsync(id))!;
        }

        public async Task<List<Factory>> GetFactoriesByIds(List<int> ids)
        {
            var result = await _context.Factories.ToListAsync();
            return result.Where(x => ids.Contains(x.Id)).ToList();
        }

        public void Update(Factory factory)
        {
            _context.Factories.Update(factory);
        }
    }
}
