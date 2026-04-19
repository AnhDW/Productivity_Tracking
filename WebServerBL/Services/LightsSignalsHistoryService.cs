using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WebServerBL.Data;
using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Helpers;
using WebServerBL.Services.IServices;

namespace WebServerBL.Services
{
    public class LightsSignalsHistoryService : ILightsSignalsHistoryService
    {
        private readonly AppDbContext _context;
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
        private readonly IMapper _mapper;

        public LightsSignalsHistoryService(AppDbContext context, IMapper mapper, IDbContextFactory<AppDbContext> dbContextFactory)
        {
            _context = context;
            _mapper = mapper;
            _dbContextFactory = dbContextFactory;
        }

        public void Add(LightsSignalsHistory history)
        {
            _context.LightsSignalsHistories.Add(history);
        }

        public void Delete(LightsSignalsHistory history)
        {
            _context.LightsSignalsHistories.Remove(history);
        }

        public async Task<LightsSignalsHistory> Get(long id)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return (await context.LightsSignalsHistories.FindAsync(id))!;
        }

        public async Task<LightsSignalsHistory> GetLastLightsSignalsHistory(string deviceIp, int lightSignalId)
        {
            return (await _context.LightsSignalsHistories
                .Where(x => x.DeviceIp == deviceIp && x.LightSignalId == lightSignalId)
                .OrderByDescending(x => x.CreateTime).FirstOrDefaultAsync())!;
        }

        public async Task<List<LightsSignalsHistoryDto>> GetAll()
        {
            using var context = _dbContextFactory.CreateDbContext();
            var result = await context.LightsSignalsHistories.ToListAsync();
            return _mapper.Map<List<LightsSignalsHistoryDto>>(result);
        }

        public void Update(LightsSignalsHistory history)
        {
            _context.LightsSignalsHistories.Update(history);
        }
    }
}
