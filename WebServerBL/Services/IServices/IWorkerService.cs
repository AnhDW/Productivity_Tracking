using WebServerBL.Entities;

namespace WebServerBL.Services.IServices
{
    public interface IWorkerService
    {
        Task<List<Worker>> GetAll();
        Task<List<Worker>> GetAllAsync();
        Task<Worker> Get(int id);
        Task<Worker> GetAsync(int id);
        void Add(Worker worker);
        void Update(Worker worker);
        void Delete(Worker worker);
        Task<bool> CheckCode(string code);
    }
}
