using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WebServerBL.Data;
using WebServerBL.Entities;
using WebServerBL.Services.IServices;

namespace WebServerBL.Services
{
    public class ColorOfProportionService : IColorOfProportionService
    {
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public ColorOfProportionService(AppDbContext context, IMapper mapper, IDbContextFactory<AppDbContext> dbContextFactory)
        {
            _context = context;
            _mapper = mapper;
            _dbContextFactory = dbContextFactory;
        }

        public void Add(ColorOfProportion colorOfProportion)
        {
            _context.ColorOfProportions.Add(colorOfProportion);
        }

        public async Task<bool> CheckPing(double rate)
        {
            rate = Math.Round(rate, 1);

            if (rate < 0) return true;
            if (rate > 100) return false;

            using var context = _dbContextFactory.CreateDbContext();
            var color = await context.ColorOfProportions.AsNoTracking()
                .FirstOrDefaultAsync(x => Math.Round(x.StartingRate, 1) <= rate
                                       && Math.Round(x.EndingRate, 1) >= rate);

            if (color == null)
            {
                return false;
            }

            return color.IsPing;
        }

        public async Task<string> GetPingType(double rate)
        {
            rate = Math.Round(rate, 1);

            if (rate < 0) return "fire";
            if (rate > 100) return "";

            using var context = _dbContextFactory.CreateDbContext();
            var color = await context.ColorOfProportions.AsNoTracking()
                .FirstOrDefaultAsync(x => Math.Round(x.StartingRate, 1) <= rate
                                       && Math.Round(x.EndingRate, 1) >= rate);

            if (color == null)
            {
                return "fire";
            }

            return color.PingType;
        }

        public void Delete(ColorOfProportion colorOfProportion)
        {
            _context.ColorOfProportions.Remove(colorOfProportion);
        }

        public async Task<ColorOfProportion> Get(int id)
        {
            return (await _context.ColorOfProportions.FindAsync(id))!;
        }

        public async Task<List<ColorOfProportion>> GetAll()
        {
            return await _context.ColorOfProportions.ToListAsync();
        }

        public async Task<string> GetColorByRate(double rate)
        {
            rate = Math.Round(rate, 1);

            if (rate < 0) return "e74646";
            if (rate > 100) return "84cc16";

            using var context = _dbContextFactory.CreateDbContext();
            var color = await context.ColorOfProportions.AsNoTracking()
                .FirstOrDefaultAsync(x => Math.Round(x.StartingRate, 1) <= rate
                                       && Math.Round(x.EndingRate, 1) >= rate);

            return color?.ColorCode ?? "000000";
        }

        public void Update(ColorOfProportion colorOfProportion)
        {
            _context.ColorOfProportions.Update(colorOfProportion);
        }
    }
}
