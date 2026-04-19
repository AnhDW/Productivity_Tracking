using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using WebServerBL.Data;
using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Services.IServices;

namespace WebServerBL.Services
{
    public class RecordLightSignalService : IRecordLightSignalService
    {
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public RecordLightSignalService(AppDbContext context, IMapper mapper, IDbContextFactory<AppDbContext> dbContextFactory)
        {
            _context = context;
            _mapper = mapper;
            _dbContextFactory = dbContextFactory;
        }

        public void Add(RecordLightSignal recordLightSignal)
        {
            _context.RecordLightsSignals.Add(recordLightSignal);
        }

        public async Task<bool> Check(string deviceIp, int lightSignalId)
        {
            return await _context.RecordLightsSignals.AnyAsync(x => x.DeviceIp == deviceIp && x.LightSignalId == lightSignalId);
        }

        public async Task<bool> CheckLedOn()
        {
            return await _context.RecordLightsSignals.AnyAsync(x => x.IsLight == true);
        }

        public async Task<bool> CheckLedOn(string deviceIp, int lightSignalId)
        {
            var result = await _context.RecordLightsSignals.FirstOrDefaultAsync(x => x.DeviceIp == deviceIp && x.LightSignalId == lightSignalId);
            if(result == null)
            {
                return false;
            }
            return result.IsLight;
        }

        public async Task<bool> CheckLedOffByColor(int lightSignalId)
        {
            var result = await _context.RecordLightsSignals.Where(x=>x.LightSignalId==lightSignalId).ToListAsync();
            return result.Any(x => !x.IsLight);
        }

        public void Delete(RecordLightSignal recordLightSignal)
        {
            _context.RecordLightsSignals.Remove(recordLightSignal);
        }

        public async Task<RecordLightSignal> Get(string deviceIp, int lightSignalId)
        {
            return (await _context.RecordLightsSignals.FindAsync(deviceIp, lightSignalId))!;
        }

        public async Task<List<RecordLightSignal>> GetAll()
        {
            return await _context.RecordLightsSignals.ToListAsync();
        }

        public async Task<List<RecordLightSignal>> GetLedOn()
        {
            var records = await _context.RecordLightsSignals
                .Where(x => x.IsLight && x.CreateTime <= DateTime.UtcNow && x.IsSound)
                .ToListAsync();

            return records;
        }

        public void Update(RecordLightSignal recordLightSignal)
        {
            _context.RecordLightsSignals.Update(recordLightSignal);
        }

        public async Task<List<RecordLightSignal>> GetByColor(int lightSignalId)
        {
            return await _context.RecordLightsSignals.Where(x => x.LightSignalId == lightSignalId).ToListAsync();
        }

        public async Task<List<RecordLightSignalDto>> GetAll(string deviceIp)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return _mapper.Map<List<RecordLightSignalDto>>(await context.RecordLightsSignals.Where(x => x.DeviceIp == deviceIp).ToListAsync());
        }

        public async Task<List<RecordLightSignal>> GetLedOnNotSound()
        {
            var records = await _context.RecordLightsSignals
                .Where(x => x.IsLight && x.CreateTime <= DateTime.UtcNow && !x.IsSound)
                .ToListAsync();

            return records;
        }

        public async Task<List<RecordLightSignal>> GetByDeviceIp(string deviceIp)
        {
            var records = await _context.RecordLightsSignals
                .Where(x => x.DeviceIp == deviceIp)
                .ToListAsync();
            return records;
        }

        public async Task<bool> CheckActiveByDevice(string deviceIp)
        {
            return await _context.RecordLightsSignals
                .AnyAsync(x => x.DeviceIp == deviceIp && x.IsLight);
        }
    }
}
