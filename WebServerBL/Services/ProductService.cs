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
    public class ProductService : IProductService
    {
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public ProductService(IDbContextFactory<AppDbContext> dbContextFactory, IMapper mapper, AppDbContext context)
        {
            _dbContextFactory = dbContextFactory;
            _mapper = mapper;
            _context = context;
        }

        public void Add(Product product)
        {
            _context.Products.Add(product);
        }

        public async Task<bool> CheckProductCode(string productCode)
        {
            var context = _dbContextFactory.CreateDbContext();
            return await context.Products.AnyAsync(x => x.ProductCode == productCode);
        }

        public async Task<bool> CheckProductName(string productName)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return await context.Products.AnyAsync(x => x.Name == productName);
        }

        public void Delete(Product product)
        {
            _context.Products.Remove(product);
        }

        public async Task<Product> Get(int id)
        {
            using var context = _dbContextFactory.CreateDbContext();
            return (await context.Products.FindAsync(id))!;
        }

        public async Task<PagedList<ProductDto>> GetAll(ProductParams productParams)
        {
            using var context = _dbContextFactory.CreateDbContext();
            var query = context.Products.AsNoTracking().AsQueryable();

            return await PagedList<ProductDto>.CreateAsync(
                query.ProjectTo<ProductDto>(_mapper.ConfigurationProvider),
                productParams.PageNumber,
                productParams.PageSize);
        }

        public async Task<List<Product>> GetAll()
        {
            using var context = _dbContextFactory.CreateDbContext();
            return await context.Products.ToListAsync();
        }

        public void Update(Product product)
        {
            _context.Products.Update(product);
        }
    }
}
