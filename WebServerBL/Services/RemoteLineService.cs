using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WebServerBL.Data;
using WebServerBL.Entities;
using WebServerBL.Services.IServices;

namespace WebServerBL.Services
{
    public class RemoteLineService : IRemoteLineService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public RemoteLineService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public void Add(RemoteLine remoteLine)
        {
            _context.RemoteLines.Add(remoteLine);
        }

        public void Delete(RemoteLine remoteLine)
        {
            _context.RemoteLines.Remove(remoteLine);
        }

        public async Task<RemoteLine> Get(string ip)
        {
            return (await _context.RemoteLines.FirstOrDefaultAsync(x => x.Ip == ip))!;
        }

        public async Task<List<RemoteLine>> GetAll()
        {
            return await _context.RemoteLines.ToListAsync();
        }

        public async Task<bool> GetStatus(string ip)
        {
            var result = await _context.RemoteLines.FindAsync(ip);
            return result == null ? false : result.Status;
        }

        public void Update(RemoteLine remoteLine)
        {
            _context.RemoteLines.Update(remoteLine);
        }
    }
}
