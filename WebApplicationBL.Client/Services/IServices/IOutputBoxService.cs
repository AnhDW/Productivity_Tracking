using WebApplicationBL.Client.Models;

namespace WebApplicationBL.Client.Services.IServices
{
    public interface IOutputBoxService
    {
        Task<ResponseDto?> GetAll(int pageNumber);
        Task<ResponseDto?> Get(int id);
        Task<ResponseDto?> Add(OutputBoxDto outputBoxDto);
        Task<ResponseDto?> Update(OutputBoxDto outputBoxDto);
        Task<ResponseDto?> Delete(int id);
    }
}
