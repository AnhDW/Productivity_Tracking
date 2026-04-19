using Microsoft.AspNetCore.Mvc;
using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Helpers;

namespace WebServerBL.Services.IServices
{
    public interface IUserLineService
    {
        Task<PagedList<UserLineDto>> GetAll(UserLineParams userLineParams);
        Task<List<UserLine>> GetUserLines();
        Task<List<int>> GetLineIdsByUser(string userId);
        Task<UserLine> Get(int id);
        Task<UserLine> Get(int lineId, string userId);
        void Add(UserLine userLine);
        void Update(UserLine userLine);
        void Delete(UserLine userLine);
        Task<bool> CheckExists(string userId, int lineId);

    }
}
