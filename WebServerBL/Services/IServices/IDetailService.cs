using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Helpers;

namespace WebServerBL.Services.IServices
{
    public interface IDetailService
    {
        Task<PagedList<DetailDto>> GetAll(DetailParams detailParams);
        Task<List<Detail>> GetAll();
        Task<List<Detail>> GetAll(int clusterId, DateTime date);
        Task<Detail> Get(int id);
        Task<Detail> Get(string detailName);
        void Add(Detail detail);
        void Update(Detail detail);
        void Delete(Detail detail);
        Task<bool> CheckDetailCode(string detailCode);
        Task<bool> CheckDetailName(string detailName);
    }
}
