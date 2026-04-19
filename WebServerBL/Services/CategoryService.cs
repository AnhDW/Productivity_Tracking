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
    public class CategoryService : ICategoryService
    {
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
        private readonly AppDbContext _context;
        private IMapper _mapper;

        public CategoryService(IDbContextFactory<AppDbContext> dbContextFactory, AppDbContext context, IMapper mapper)
        {
            _dbContextFactory = dbContextFactory;
            _context = context;
            _mapper = mapper;
        }

        public void Add(Category category)
        {
            _context.Categories.Add(category);
        }

        public void Delete(Category category)
        {
            _context.Categories.Remove(category);
        }

        public async Task<PagedList<CategoryDto>> GetAll(CategoryParams categoryParams)
        {
            var query = _context.Categories.AsQueryable();

            return await PagedList<CategoryDto>.CreateAsync(
                query.ProjectTo<CategoryDto>(_mapper.ConfigurationProvider), 
                categoryParams.PageNumber, 
                categoryParams.PageSize);
        }

        public async Task<List<Category>> GetAll()
        {
            return await _context.Categories.ToListAsync();
        }

        public async Task<Category> GetById(int id)
        {
            return (await _context.Categories.FindAsync(id))!;
        }

        public void Update(Category category)
        {
            _context.Categories.Update(category);
        }
    }
}
