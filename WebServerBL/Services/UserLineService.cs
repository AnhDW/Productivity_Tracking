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
    public class UserLineService : IUserLineService
    {
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public UserLineService(AppDbContext context, IMapper mapper, IDbContextFactory<AppDbContext> dbContextFactory)
        {
            _context = context;
            _mapper = mapper;
            _dbContextFactory = dbContextFactory;
        }

        public void Add(UserLine userLine)
        {
            _context.UserLines.Add(userLine);
        }

        public async Task<bool> CheckExists(string userId, int lineId)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return await context.UserLines.AnyAsync(x => x.UserId == userId && x.LineId == lineId);
        }

        public void Delete(UserLine userLine)
        {
            _context.UserLines.Remove(userLine);
        }

        public async Task<UserLine> Get(int id)
        {
            return (await _context.UserLines.FindAsync(id))!;
        }

        public async Task<UserLine> Get(int lineId, string userId)
        {
            return (await _context.UserLines.FirstOrDefaultAsync(x => x.LineId == lineId && x.UserId == userId))!;
        }

        public async Task<PagedList<UserLineDto>> GetAll(UserLineParams userLineParams)
        {
            var query = _context.UserLines.AsQueryable();

            if(userLineParams.UserId != null)
            {
                query = query.Where(x => x.UserId == userLineParams.UserId);
            }

            if(userLineParams.LineId != null)
            {
                query = query.Where(x => x.LineId == userLineParams.LineId);
            }

            return await PagedList<UserLineDto>.CreateAsync(
                query.AsNoTracking().ProjectTo<UserLineDto>(_mapper.ConfigurationProvider),
                userLineParams.PageNumber,
                userLineParams.PageSize
                );
        }

        public async Task<List<int>> GetLineIdsByUser(string userId)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var userLines = await context.UserLines.Where(x => x.UserId == userId).ToListAsync();
            return userLines.Select(x=>x.LineId).ToList();
        }

        public async Task<List<UserLine>> GetUserLines()
        {
            return await _context.UserLines.ToListAsync();
        }

        public void Update(UserLine userLine)
        {
            _context.UserLines.Update(userLine);
        }
    }
}
