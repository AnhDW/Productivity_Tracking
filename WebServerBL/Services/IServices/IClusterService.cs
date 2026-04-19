using WebServerBL.Dtos;
using WebServerBL.Entities;
using WebServerBL.Helpers;

namespace WebServerBL.Services.IServices
{
    public interface IClusterService
    {
        Task<PagedList<ClusterDto>> GetAll(ClusterParams clusterParams);
        Task<List<Cluster>> GetClusters();
        Task<List<Cluster>> GetClusters(int lineId);
        Task<int> NumberOfClustersInLine(int lineId);
        Task<Cluster> GetClusterName(int lineId, string clusterName);
        Task<Cluster> GetLastCluster(int lineId);
        Task<Cluster> Get(int id);
        Task<Cluster> GetByLightBox(string deviceIp);
        Task<Cluster> GetByLightBoxAsync(string deviceIp);
        void Add(Cluster cluster);
        void Update(Cluster cluster);
        void Delete(Cluster cluster);
        Task<bool> CheckClusterCode(string clusterCode);
        Task<bool> CheckClusterName(int lineId, string clusterName);
    }
}
