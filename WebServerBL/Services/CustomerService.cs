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
    public class CustomerService : ICustomerService
    {
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
        private readonly AppDbContext _context;
        private IMapper _mapper;

        public CustomerService(IDbContextFactory<AppDbContext> dbContextFactory, AppDbContext context, IMapper mapper)
        {
            _dbContextFactory = dbContextFactory;
            _context = context;
            _mapper = mapper;
        }

        public void Add(Customer customer)
        {
            _context.Customers.Add(customer);
        }

        public void Delete(Customer customer)
        {
            _context.Customers.Remove(customer);
        }

        public async Task<PagedList<CustomerDto>> GetAll(CustomerParams customerParams)
        {
            var query = _context.Customers.AsQueryable();

            return await PagedList<CustomerDto>.CreateAsync(
                query.AsNoTracking().ProjectTo<CustomerDto>(_mapper.ConfigurationProvider),
                customerParams.PageNumber,
                customerParams.PageSize);
        }

        public async Task<List<Customer>> GetAll()
        {
            return await _context.Customers.ToListAsync();
        }

        public async Task<Customer> GetById(int id)
        {
            return (await _context.Customers.FindAsync(id))!;
        }

        public void Update(Customer customer)
        {
            _context.Customers.Update(customer);
        }
    }
}
