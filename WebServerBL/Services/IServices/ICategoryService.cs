using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Helpers;

namespace WebServerBL.Services.IServices
{
    public interface ICategoryService
    {
        Task<PagedList<CategoryDto>> GetAll(CategoryParams categoryParams);
        Task<List<Category>> GetAll();
        Task<Category> GetById(int id);
        void Add(Category category);
        void Update(Category category);
        void Delete(Category category);
    }
}
