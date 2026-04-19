using Microsoft.EntityFrameworkCore;
using WebServerBL.Data;
using WebServerBL.Entities;
using WebServerBL.Services.IServices;

namespace WebServerBL.Services
{
    public class WorkerService : IWorkerService
    {
        private readonly AppDbContext _context;
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;

        public WorkerService(AppDbContext context, IDbContextFactory<AppDbContext> dbContextFactory)
        {
            _context = context;
            _dbContextFactory = dbContextFactory;
        }

        public void Add(Worker worker)
        {
            _context.Workers.Add(worker);
        }

        public async Task<bool> CheckCode(string code)
        {
            return await _context.Workers.AnyAsync(x => x.Code == code);
        }

        public void Delete(Worker worker)
        {
            _context.Workers.Remove(worker);
        }

        public async Task<Worker> Get(int id)
        {
            return (await _context.Workers.FindAsync(id))!;
        }

        public async Task<List<Worker>> GetAll()
        {
            return await _context.Workers.ToListAsync();
        }

        public async Task<List<Worker>> GetAllAsync()
        {
            using var context = _dbContextFactory.CreateDbContext();
            return await context.Workers.ToListAsync();
        }

        public async Task<Worker> GetAsync(int id)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return (await context.Workers.FindAsync(id))!;
        }

        public void Update(Worker worker)
        {
            _context.Workers.Update(worker);
        }
    }
}
