using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Helpers;

namespace WebServerBL.Services.IServices
{
    public interface IUserService
    {
        Task<List<UserDto>> GetUsers();
        Task<List<ApplicationUser>> GetApplicationUsers(string userName);
        Task<List<ApplicationUser>> GetApplicationUsers();
        Task<List<ApplicationUser>> GetApplicationUsersByIds(List<string> userIds);
        Task<List<ApplicationUser>> GetUsersByLineCode(int lineCode);
        Task<PagedList<UserDto>> GetAll(UserParams userParams);
        Task<List<UserDto>> GetUsersByCodes(List<string> codes);
        Task<List<string>> GetUserIdsByCodes(List<string> codes);
        Task<ApplicationUser> GetUserByQrCode(string qrCode);
        Task<ApplicationUser> GetUserById(string id);
        Task<ApplicationUser> GetUserByIdAsync(string id);
        Task<ApplicationUser> GetUserByCode(string code);
        Task<bool> CheckUserById(string id);
        Task<bool> CheckUserByCode(string code);
        void Update(ApplicationUser user);
        Task<bool> SaveAllChange();
    }
}
