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
    public class LightBoxService : ILightBoxService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public LightBoxService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public void Add(LightBox lightBox)
        {
            _context.LightBoxes.Add(lightBox);
        }

        public async Task<bool> CheckLightBox(string deviceIp)
        {
            return await _context.LightBoxes.AnyAsync(x => x.IpDevice == deviceIp);
        }

        public void Delete(LightBox lightBox)
        {
            _context.LightBoxes.Remove(lightBox);
        }

        public async Task<LightBox> Get(string deviceIp)
        {
            return (await _context.LightBoxes.FindAsync(deviceIp))!;
        }

        public async Task<List<LightBox>> GetAll()
        {
            return await _context.LightBoxes.OrderBy(x=>x.Name).ToListAsync();
        }

        public async Task<PagedList<LightBoxDto>> GetAll(LightBoxParams lightBoxParams)
        {
            var query = _context.LightBoxes.OrderBy(x=>x.Name).AsQueryable();

            return await PagedList<LightBoxDto>.CreateAsync(
                query.AsNoTracking().ProjectTo<LightBoxDto>(_mapper.ConfigurationProvider),
                lightBoxParams.PageNumber,
                lightBoxParams.PageSize);
        }

        public async Task<List<LightBoxDisplayDto>> GetAllDisplay()
        {
            return _mapper.Map<List<LightBoxDisplayDto>>(await _context.LightBoxes.ToListAsync());
        }

        public void Update(LightBox lightBox)
        {
            _context.LightBoxes.Update(lightBox);
        }
    }
}
