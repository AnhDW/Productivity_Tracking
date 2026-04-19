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
    public class OutputBoxService : IOutputBoxService
    {
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
        private readonly AppDbContext _context;
        private IMapper _mapper;

        public OutputBoxService(AppDbContext context, IMapper mapper, IDbContextFactory<AppDbContext> dbContextFactory)
        {
            _context = context;
            _mapper = mapper;
            _dbContextFactory = dbContextFactory;
        }

        public void Add(OutputBox outputBox)
        {
            _context.OutputBoxes.Add(outputBox);
        }

        public void Delete(OutputBox outputBox)
        {
            _context.OutputBoxes.Remove(outputBox);
        }

        public async Task<OutputBox> Get(string deviceCode)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return (await context.OutputBoxes.FindAsync(deviceCode))!;
        }

        public async Task<PagedList<OutputBoxDto>> GetAll(OutputBoxParams outputBoxParams)
        {
            var query = _context.OutputBoxes.OrderBy(x=>x.LineId).ThenBy(x=>x.Name).AsQueryable();

            if (outputBoxParams.IpDevice != null && outputBoxParams.IpDevice != "")
            {
                query = query.Where(x => x.DeviceCode.Contains(outputBoxParams.IpDevice));
            }

            return await PagedList<OutputBoxDto>.CreateAsync(
                query.AsNoTracking().ProjectTo<OutputBoxDto>(_mapper.ConfigurationProvider),
                outputBoxParams.PageNumber,
                outputBoxParams.PageSize);
        }

        public async Task<List<OutputBoxDto>> GetAll(int lineId)
        {
            return _mapper.Map<List<OutputBoxDto>>(await _context.OutputBoxes.Where(x => x.LineId == lineId || x.LineId == null).OrderBy(x => x.Name).ToListAsync());
        }

        public async Task<List<OutputBox>> GetAll()
        {
            using var context = _dbContextFactory.CreateDbContext();
            return await context.OutputBoxes.ToListAsync();
        }

        public async Task<bool> IsExists(string deviceCode)
        {
            return await _context.OutputBoxes.AnyAsync(x => x.DeviceCode == deviceCode);
        }

        public void Update(OutputBox outputBox)
        {
            _context.OutputBoxes.Update(outputBox);
        }
    }
}
