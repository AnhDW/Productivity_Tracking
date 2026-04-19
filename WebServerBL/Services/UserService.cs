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
    public class UserService : IUserService
    {
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public UserService(AppDbContext context, IMapper mapper, IDbContextFactory<AppDbContext> dbContextFactory)
        {
            _context = context;
            _mapper = mapper;
            _dbContextFactory = dbContextFactory;
        }

        public async Task<bool> CheckUserByCode(string code)
        {
            return await _context.Users.AnyAsync(x=>x.UserCode == code);
        }

        public async Task<List<ApplicationUser>> GetApplicationUsers(string userName)
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<ApplicationUser> GetUserByCode(string code)
        {
            return (await _context.Users.FirstOrDefaultAsync(x => x.UserCode == code))!;
        }

        public async Task<ApplicationUser> GetUserById(string id)
        {
            return (await _context.Users.Include(x => x.UserLines).FirstOrDefaultAsync(x => x.Id == id))!;
        }

        public async Task<ApplicationUser> GetUserByQrCode(string qrCode)
        {
            return (await _context.Users.FirstOrDefaultAsync(x=>x.QRCode == qrCode))!;
        }

        public async Task<List<string>> GetUserIdsByCodes(List<string> codes)
        {
            var result = await _context.Users.Where(x => codes.Contains(x.UserCode)).ToListAsync();
            return result.Select(x => x.Id).ToList();
        }

        public async Task<List<UserDto>> GetUsers()
        {
            using var context = _dbContextFactory.CreateDbContext();
            return _mapper.Map<List<UserDto>>(await context.Users.ToListAsync());
        }

        public async Task<PagedList<UserDto>> GetAll(UserParams userParams)
        {
            var query = _context.Users.AsQueryable();

            if (userParams.Code != null)
            {
                query = query.Where(x => x.UserCode.Contains(userParams.Code));
            }
            if(userParams.FullName != null)
            {
                query = query.Where(x => x.FullName.Contains(userParams.FullName));
            }
            return await PagedList<UserDto>.CreateAsync(
                query.AsNoTracking().ProjectTo<UserDto>(_mapper.ConfigurationProvider),
                userParams.PageNumber,
                userParams.PageSize);
        }

        public async Task<List<UserDto>> GetUsersByCodes(List<string> codes)
        {
            var users = await _context.Users.ToListAsync();
            return _mapper.Map<List<UserDto>>(users.Where(x => codes.Contains(x.UserCode)).ToList());
        }

        public Task<List<ApplicationUser>> GetUsersByLineCode(int lineCode)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> SaveAllChange()
        {
            return await _context.SaveChangesAsync() > 0;
        }

        public void Update(ApplicationUser user)
        {
            _context.Users.Update(user);
        }

        public async Task<List<ApplicationUser>> GetApplicationUsers()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<bool> CheckUserById(string id)
        {
            return await _context.Users.AnyAsync(x => x.Id == id);
        }

        public async Task<ApplicationUser> GetUserByIdAsync(string id)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return (await context.Users.FindAsync(id))!;
        }

        public Task<List<ApplicationUser>> GetApplicationUsersByIds(List<string> userIds)
        {
            return _context.Users
                .Where(x => userIds.Contains(x.Id))
                .ToListAsync();
        }
    }
}
