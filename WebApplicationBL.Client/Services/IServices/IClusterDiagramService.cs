using WebApplicationBL.Client.Models;

namespace WebApplicationBL.Client.Services.IServices
{
    public interface IClusterDiagramService
    {
        Task<ResponseDto?> GetAll(int pageNumber, int clusterId);
        Task<ResponseDto?> Get(int id);
        Task<ResponseDto?> Add(ClusterDiagramDto clusterDiagramDto);
        Task<ResponseDto?> Update(ClusterDiagramDto clusterDiagramDto);
        Task<ResponseDto?> Delete(int id);
    }
}
