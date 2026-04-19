using WebApplicationBL.Client.Models;

namespace WebApplicationBL.Client.Services.IServices
{
    public interface IClusterService
    {
        Task<ResponseDto?> GetAll(int pageNumber, int lineId);
        Task<ResponseDto?> GetClusters();
        Task<ResponseDto?> GetClusters(int lineId);
        Task<ResponseDto?> GetLastCluster(int lineId);
        Task<ResponseDto?> Get(int id);
        Task<ResponseDto?> GetByLightBox(string deviceIp);
        Task<ResponseDto?> Add(ClusterDto clusterDto);
        Task<ResponseDto?> Update(ClusterDto clusterDto);
        Task<ResponseDto?> Delete(int id);
    }
}
