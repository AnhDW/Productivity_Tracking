using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using WebServerBL.Data;
using WebServerBL.Services.IServices;

namespace WebServerBL.Services
{
    public class RoleService : IRoleService
    {
        private readonly AppDbContext _context;
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
        private readonly RoleManager<IdentityRole> _roleManager;
        public RoleService(AppDbContext context, IDbContextFactory<AppDbContext> dbContextFactory, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _dbContextFactory = dbContextFactory;
            _roleManager = roleManager;
        }

        public async Task<IdentityRole> Get(string id)
        {
            return (await _context.Roles.FindAsync(id))!;
        }

        public async Task<List<IdentityRole>> GetAll()
        {
            return await _context.Roles.ToListAsync();
        }
    }
}
