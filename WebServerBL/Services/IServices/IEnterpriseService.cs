using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Helpers;

namespace WebServerBL.Services.IServices
{
    public interface IEnterpriseService
    {
        Task<PagedList<EnterpriseDto>> GetAll(EnterpriseParams enterpriseParams);
        Task<List<Enterprise>> GetAll();
        Task<List<Enterprise>> GetEnterprisesByFactoryId(int fatoryId);
        Task<List<Enterprise>> GetEnterprisesByIds(List<int> ids);
        Task<Enterprise> GetById(int id);
        void Add(Enterprise enterprise);
        void Update(Enterprise enterprise);
        void Delete(Enterprise enterprise);
        Task<bool> CheckEnterpriseById(int id);
    }
}
