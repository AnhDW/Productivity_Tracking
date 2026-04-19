using WebServerBL.Entities;

namespace WebServerBL.Services.IServices
{
    public interface IRemoteLineService
    {
        Task<List<RemoteLine>> GetAll();
        Task<RemoteLine> Get(string ip);
        void Add(RemoteLine remoteLine);
        void Update(RemoteLine remoteLine);
        void Delete(RemoteLine remoteLine);
        Task<bool> GetStatus(string ip);
    }
}
