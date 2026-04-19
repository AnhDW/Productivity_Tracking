using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Helpers;

namespace WebServerBL.Services.IServices
{
    public interface IFactoryService
    {
        Task<PagedList<FactoryDto>> GetAll(FactoryParams factoryParams);
        Task<List<Factory>> GetAll();
        Task<List<Factory>> GetFactoriesByIds(List<int> ids);
        Task<Factory> GetById(int id);
        void Add(Factory factory);
        void Update(Factory factory);
        void Delete(Factory factory);
        Task<bool> CheckFactoryCode(string code);
        Task<bool> CheckFactoryName(string name);
    }
}
