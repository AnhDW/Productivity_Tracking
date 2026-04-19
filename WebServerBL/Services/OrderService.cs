using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using WebServerBL.Data;
using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Helpers;
using WebServerBL.Services.IServices;

namespace WebServerBL.Services
{
    public class OrderService : IOrderService
    {
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public OrderService(IDbContextFactory<AppDbContext> dbContextFactory, AppDbContext context, IMapper mapper)
        {
            _dbContextFactory = dbContextFactory;
            _context = context;
            _mapper = mapper;
        }

        public void Add(Order order)
        {
            _context.Orders.Add(order);
        }

        public void Delete(Order order)
        {
            _context.Orders.Remove(order);
        }

        public async Task<Order> Get(int id)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return (await context.Orders.FindAsync(id))!;
        }

        public async Task<PagedList<OrderResultDto>> GetAll(OrderParams orderParams)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var query = context.Orders.AsNoTracking()
                .OrderByDescending(x=>x.StartDate)
                .ThenByDescending(x=>x.EndDate).AsQueryable();

            if (orderParams.ProductId != null)
            {
                query = query.Where(x => x.ProductId == orderParams.ProductId);
            }

            if (orderParams.ProductCode != null)
            {
                query = query.Where(x => x.Product.ProductCode.Contains(orderParams.ProductCode));
            }

            return await PagedList<OrderResultDto>.CreateAsync(
                query.ProjectTo<OrderResultDto>(_mapper.ConfigurationProvider),
                orderParams.PageNumber,
                orderParams.PageSize
                );
        }

        public async Task<List<Order>> GetAll()
        {
            using var context = _dbContextFactory.CreateDbContext();
            return await context.Orders.ToListAsync();
        }

        public async Task<List<Order>> GetAll(DateOnly date)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return await context.Orders.Where(x => x.StartDate <= date && x.EndDate >= date).ToListAsync();
        }

        public async Task<List<Order>> GetByIds(List<int> ids)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var result = await context.Orders.ToListAsync();
            return result.Where(x => ids.Contains(x.Id)).ToList();
        }

        public async Task<Order> GetOrderBefore(int id)
        {
            using var context = _dbContextFactory.CreateDbContext();

            var currentOrder = (await context.Orders.FirstOrDefaultAsync(x => x.Id == id))!;

            var previousOrder = await context.Orders
                .Where(x => x.StartDate < currentOrder.StartDate && x.ProductId == currentOrder.ProductId)
                .OrderByDescending(x => x.StartDate)
                .FirstOrDefaultAsync();

            return previousOrder!;
        }

        public void Update(Order order)
        {
            _context.Orders.Update(order);
        }
    }
}
