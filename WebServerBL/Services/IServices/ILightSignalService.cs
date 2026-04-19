using WebServerBL.Dtos;
using WebServerBL.Entities;

namespace WebServerBL.Services.IServices
{
    public interface ILightSignalService
    {
        Task<List<LightSignal>> GetAll();
        Task<LightSignal> Get(int id);
        Task<LightSignal> GetAsync(int id);
        Task<LightSignal> GetByColor(string color);
        Task<bool> CheckLightSignal(int id);
        void Add(LightSignal lightSignal);
        void Update(LightSignal lightSignal);
        void Delete(LightSignal lightSignal);
    }
}
