using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Helpers;

namespace WebServerBL.Services.IServices
{
    public interface IProductService
    {
        Task<PagedList<ProductDto>> GetAll(ProductParams productParams);
        Task<List<Product>> GetAll();
        Task<Product> Get(int id);
        void Add(Product product);
        void Update(Product product);
        void Delete(Product product);

        Task<bool> CheckProductName(string productName);
        Task<bool> CheckProductCode(string productCode);
    }
}
