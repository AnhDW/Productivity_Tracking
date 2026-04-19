using Microsoft.AspNetCore.Identity;

namespace WebServerBL.Services.IServices
{
    public interface IRoleService
    {
        Task<List<IdentityRole>> GetAll();
        Task<IdentityRole> Get(string id);
    }
}
