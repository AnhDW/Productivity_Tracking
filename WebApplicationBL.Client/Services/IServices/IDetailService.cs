using WebApplicationBL.Client.Models;

namespace WebApplicationBL.Client.Services.IServices
{
    public interface IDetailService
    {
        Task<ResponseDto?> GetAll(int pageNumber);
        Task<ResponseDto?> Get(int id);
        Task<ResponseDto?> Add(DetailDto detailDto);
        Task<ResponseDto?> Update(DetailDto detailDto);
        Task<ResponseDto?> Delete(int id);
    }
}
