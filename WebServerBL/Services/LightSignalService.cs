using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WebServerBL.Data;
using WebServerBL.Entities;
using WebServerBL.Services.IServices;

namespace WebServerBL.Services
{
    public class LightSignalService : ILightSignalService
    {
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public LightSignalService(AppDbContext context, IMapper mapper, IDbContextFactory<AppDbContext> dbContextFactory)
        {
            _context = context;
            _mapper = mapper;
            _dbContextFactory = dbContextFactory;
        }

        public void Add(LightSignal lightSignal)
        {
            _context.LightSignals.Add(lightSignal);
        }

        public async Task<bool> CheckLightSignal(int id)
        {
            return await _context.LightSignals.AnyAsync(x => x.Id == id);
        }

        public void Delete(LightSignal lightSignal)
        {
            _context.LightSignals.Remove(lightSignal);
        }

        public async Task<LightSignal> Get(int id)
        {
            return (await _context.LightSignals.FindAsync(id))!;
        }
        public async Task<LightSignal> GetAsync(int id)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return (await context.LightSignals.FindAsync(id))!;
        }

        public async Task<List<LightSignal>> GetAll()
        {
            return await _context.LightSignals.ToListAsync();
        }

        public async Task<LightSignal> GetByColor(string color)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return (await context.LightSignals.FirstOrDefaultAsync(x => x.ColorName == color.ToUpper().Trim()))!;
        }

        public void Update(LightSignal lightSignal)
        {
            _context.LightSignals.Update(lightSignal);
        }
    }
}
