using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Helpers;

namespace WebServerBL.Services.IServices
{
    public interface ILightBoxService
    {
        Task<PagedList<LightBoxDto>> GetAll(LightBoxParams lightBoxParams);
        Task<List<LightBox>> GetAll();
        Task<List<LightBoxDisplayDto>> GetAllDisplay();
        Task<LightBox> Get(string deviceIp);
        Task<bool> CheckLightBox(string deviceIp);
        void Add(LightBox lightBox);
        void Update(LightBox lightBox);
        void Delete(LightBox lightBox);
    }
}
