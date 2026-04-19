using WebApplicationBL.Client.Models;

namespace WebApplicationBL.Client.Services.IServices
{
    public interface IClusterDiagramDetailService
    {
        Task<ResponseDto?> GetAll(int pageNumber, int clusterDiagramId);
        Task<ResponseDto?> Get(int id);
        Task<ResponseDto?> Add(ClusterDiagramDetailDto clusterDiagramDetailDto);
        Task<ResponseDto?> Update(ClusterDiagramDetailDto clusterDiagramDetailDto);
        Task<ResponseDto?> Delete(int id);
    }
}
