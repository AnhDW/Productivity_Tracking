using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Helpers;

namespace WebServerBL.Services.IServices
{
    public interface IOutputBoxService
    {
        Task<PagedList<OutputBoxDto>> GetAll(OutputBoxParams outputBoxParams);
        Task<List<OutputBox>> GetAll();
        Task<List<OutputBoxDto>> GetAll(int lineId);
        Task<OutputBox> Get(string deviceCode);
        Task<bool> IsExists(string deviceCode);
        void Add(OutputBox outputBox);
        void Update(OutputBox outputBox);
        void Delete(OutputBox outputBox);
    }
}
