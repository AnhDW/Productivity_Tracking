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
    public class ProductionPlanService : IProductionPlanService
    {
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public ProductionPlanService(IDbContextFactory<AppDbContext> dbContextFactory, IMapper mapper, AppDbContext context)
        {
            _dbContextFactory = dbContextFactory;
            _mapper = mapper;
            _context = context;
        }

        public void Add(ProductionPlan productionPlan)
        {
            _context.ProductionPlans.Add(productionPlan);
        }

        public void Delete(ProductionPlan productionPlan)
        {
            _context.ProductionPlans.Remove(productionPlan);
        }

        public void DeleteRange(List<ProductionPlan> productionPlans)
        {
            _context.ProductionPlans.RemoveRange(productionPlans);
        }

        public async Task<ProductionPlan> Get(long trackOutputId, int orderId)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return (await context.ProductionPlans.FindAsync(trackOutputId, orderId))!;
        }

        public async Task<PagedList<ProductionPlanResultDto>> GetAll(ProductionPlanParams productionPlanParams)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var query = context.ProductionPlans.AsNoTracking().AsQueryable();
            if (productionPlanParams.TrackOutputId != null)
            {
                query = query.Where(x => x.TrackOutputId == productionPlanParams.TrackOutputId);
            }
            return await PagedList<ProductionPlanResultDto>.CreateAsync(
                query.ProjectTo<ProductionPlanResultDto>(_mapper.ConfigurationProvider),
                productionPlanParams.PageNumber,
                productionPlanParams.PageSize
                );
        }

        public async Task<List<ProductionPlan>> GetAll()
        {
            using var context = _dbContextFactory.CreateDbContext();
            return await context.ProductionPlans.ToListAsync();
        }

        public async Task<List<ProductionPlan>> GetAll(long trackOutputId)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return await context.ProductionPlans.Include(x=>x.Order)
                .Where(x=>x.TrackOutputId==trackOutputId)
                .OrderBy(x=>x.Order.StartDate)
                .ToListAsync();
        }

        public async Task<List<ProductionPlan>> GetByTrackOutputId(long trackOutputId)
        {
            return await _context.ProductionPlans.Include(x => x.Order)
                 .Where(x => x.TrackOutputId == trackOutputId)
                 .OrderBy(x => x.Order.StartDate)
                 .ToListAsync();
        }

        public async Task<List<ProductionPlan>> GetByTrackOutputIds(List<long> trackOutputIds)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var result = await context.ProductionPlans.ToListAsync();
            return result.Where(x => trackOutputIds.Contains(x.TrackOutputId)).ToList();
        }

        //public async Task<List<ProductionPlan>> GetAll(long trackOutputId)
        //{
        //    return await _context.ProductionPlans.Include(x => x.Order)
        //        .Where(x => x.TrackOutputId == trackOutputId)
        //        .OrderBy(x => x.Order.StartDate)
        //        .ToListAsync();
        //}
        public void Update(ProductionPlan productionPlan)
        {
            _context.ProductionPlans.Update(productionPlan);
        }
    }
}
