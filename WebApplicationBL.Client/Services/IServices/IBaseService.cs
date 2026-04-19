using WebApplicationBL.Client.Models;

namespace WebApplicationBL.Client.Services.IServices
{
    public interface IBaseService
    {
        Task<ResponseDto?> SendAsync(RequestDto requestDto, bool withBearer = true);
    }
}
