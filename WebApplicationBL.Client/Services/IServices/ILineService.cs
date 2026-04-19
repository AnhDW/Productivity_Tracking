using WebApplicationBL.Client.Models;

namespace WebApplicationBL.Client.Services.IServices
{
    public interface ILineService
    {
        Task<ResponseDto?> GetAll(int pageNumber);
        Task<ResponseDto?> GetLines();
        Task<ResponseDto?> Get(int id);
        Task<ResponseDto?> Add(LineDto lineDto);
        Task<ResponseDto?> Update(LineDto lineDto);
        Task<ResponseDto?> Delete(int id);
        Task<ResponseDto?> CheckLineCode(int serialNumber);
        Task<ResponseDto?> CheckLineName(string lineName);
    }
}
